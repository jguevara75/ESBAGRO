Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.Data
Imports System.Data.Common
Imports System.Data.SqlClient
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades
Public Class ADCompra
    Private Shared sSentenciaSql As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared NombreClase As String = "ADCompra"

    ''' <summary>
    ''' Obtiene todos los cheques activos 
    ''' </summary>
    ''' <retorna>Un Objecto base de datos</retorna>
    Public Shared Function ValidarCompraSinRecibo(ByVal psNumeroCompra As String, ByVal pnProveedor As Integer) As Double
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "spValidarCompraSinRecibo"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, psNumeroCompra, pnProveedor)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)

            Return SUConversiones.ConvierteAInt(objDbSistemaGerencial.ExecuteScalar(dbCommand))
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    ''' <summary>
    ''' Obtiene todos los cheques activos 
    ''' </summary>
    ''' <retorna>Un Objecto base de datos</retorna>
    Public Shared Function VerificaNumeroCompra(ByVal psNumeroCompra As String) As DataTable
        Dim objDbSistemaGerencial As Database = Coneccion.CrearObjectoBaseDatos()
        Dim sp As String = "verificaNumeroFactura"
        Dim dbCommand As DbCommand
        Try
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, psNumeroCompra)
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)

            Return objDbSistemaGerencial.ExecuteDataSet(dbCommand).Tables(0)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Sub IngresaMaestroCompra(ByVal objDbSistemaGerencial As Database, ByVal objMaestroCompra As SEEncabezadoCompra, ByVal objTrans As DbTransaction)
        Dim sp As String = "GrabaComprasEnc"
        Dim dbCommand As DbCommand = Nothing
        Try
            sSentenciaSql = String.Empty
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, objMaestroCompra.registro, objMaestroCompra.numero,
                                                                      objMaestroCompra.numfechaing, objMaestroCompra.fechaingreso,
                                                                      objMaestroCompra.vendregistro, objMaestroCompra.cliregistro,
                                                                      objMaestroCompra.clinombre, objMaestroCompra.subtotal,
                                                                      objMaestroCompra.impuesto, objMaestroCompra.retencion,
                                                                      objMaestroCompra.total, objMaestroCompra.userregistro,
                                                                      objMaestroCompra.agenregistro, objMaestroCompra.impreso,
                                                                      objMaestroCompra.deptregistro, objMaestroCompra.negregistro,
                                                                      objMaestroCompra.tipoCompra, objMaestroCompra.diascredito,
                                                                      objMaestroCompra.tipocambio, objMaestroCompra.status)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            objDbSistemaGerencial.ExecuteNonQuery(dbCommand, objTrans)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Shared Sub IngresaDetalleCompra(ByVal objDbSistemaGerencial As Database, ByVal lstDetalleCompra As List(Of SEDetalleCompra),
                                           ByVal objTrans As DbTransaction, ByVal IdAgencia As Integer, ByVal NumFechaIng As Integer,
                                           ByVal strNumero As String, ByVal pnIdProveedor As Integer)
        Dim sp As String = "GrabaComprasDet"
        Dim dbCommand As DbCommand = Nothing
        Try
            For i As Int32 = 0 To lstDetalleCompra.Count - 1
                dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, 0, lstDetalleCompra(i).prodregistro,
                                                                           lstDetalleCompra(i).cantidad, lstDetalleCompra(i).precio,
                                                                           lstDetalleCompra(i).valor, lstDetalleCompra(i).igv,
                                                                           IdAgencia, NumFechaIng, strNumero, lstDetalleCompra(i).EsBonificacion,
                                                                           pnIdProveedor, lstDetalleCompra(i).NumeroLote, lstDetalleCompra(i).FechaVence)
                sSentenciaSql = String.Empty
                sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
                objDbSistemaGerencial.ExecuteNonQuery(dbCommand, objTrans)
            Next
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub
    Public Shared Sub IngresaMovimientoProducto(ByVal objDbSistemaGerencial As Database, ByVal lstDetalleCompra As List(Of SEDetalleCompra),
                                                ByVal objTrans As DbTransaction, ByVal objCompra As SEEncabezadoCompra, ByVal strTipoMov As String)
        Dim sp As String = "sp_IngProductoMovim"
        Dim lsObservacion As String = String.Empty
        Dim dbCommand As DbCommand = Nothing
        Try
            sSentenciaSql = String.Empty
            For i As Int32 = 0 To lstDetalleCompra.Count - 1
                dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, 0, objCompra.numfechaing, Format(Now, "Hmmss"), objCompra.agenregistro,
                                                                           lstDetalleCompra(i).prodregistro, objCompra.fechaingreso,
                                                                           objCompra.numero, strTipoMov, "COR", objCompra.total,
                                                                           lstDetalleCompra(i).cantidad, lstDetalleCompra(i).precio, lstDetalleCompra(i).valor, "", "", objCompra.userregistro,
                                                                           0, 0, 0, 1, lstDetalleCompra(i).FechaVence, lstDetalleCompra(i).NumeroLote, lsObservacion, objCompra.cliregistro)
                sSentenciaSql = String.Empty
                sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
                objDbSistemaGerencial.ExecuteNonQuery(dbCommand, objTrans)
            Next
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub
    Public Shared Sub IngresaTransaccionCompra(ByVal objMaestroCompra As SEEncabezadoCompra, ByVal lstDetalleCompra As List(Of SEDetalleCompra), ByVal intTipoCompra As Integer)
        Dim objConexion As Database = Nothing
        Dim transaction1 As DbTransaction
        Dim tipoMov As String
        Try
            objConexion = Coneccion.CrearObjectoBaseDatos()
            Using connection1 As DbConnection = objConexion.CreateConnection()
                connection1.Open()
                transaction1 = connection1.BeginTransaction()
                Try
                    'If intTipoCompra = 3 Or intTipoCompra = 6 Then
                    If intTipoCompra = ENTipoCompra.COMPRA_ANULAR_CONTADO Or intTipoCompra = ENTipoCompra.COMPRA_ANULAR_CREDITO Then
                        tipoMov = "AC"
                        objMaestroCompra.fechaingreso = Format(Now, "dd-MMM-yyyy")
                    Else
                        tipoMov = "EC"
                    End If

                    'If intTipoCompra = 1 Or intTipoCompra = 2 Or intTipoCompra = 4 Or intTipoCompra = 5 Or intTipoCompra = 7 Or intTipoCompra = 8 Then
                    If intTipoCompra = ENTipoCompra.COMPRA_CREDITO Or intTipoCompra = ENTipoCompra.COMPRA_IMPRIMIR_CREDITO Or
                        intTipoCompra = ENTipoCompra.COMPRA_CONTADO Or intTipoCompra = ENTipoCompra.COMPRA_IMPRIMIR_CONTADO Or
                        intTipoCompra = ENTipoCompra.COMPRA_MANUAL_CREDITO Or intTipoCompra = ENTipoCompra.COMPRA_MANUAL_CONTADO Or
                        intTipoCompra = ENTipoCompra.COMPRA_ANULAR_CONTADO Or intTipoCompra = ENTipoCompra.COMPRA_ANULAR_CREDITO Then
                        IngresaMaestroCompra(objConexion, objMaestroCompra, transaction1)
                    End If
                    'If intTipoCompra = 1 Or intTipoCompra = 4 Or intTipoCompra = 7 Or intTipoCompra = 8 Then
                    If intTipoCompra = ENTipoCompra.COMPRA_CREDITO Or intTipoCompra = ENTipoCompra.COMPRA_CONTADO Or
                       intTipoCompra = ENTipoCompra.COMPRA_MANUAL_CREDITO Or intTipoCompra = ENTipoCompra.COMPRA_MANUAL_CONTADO Then
                        IngresaDetalleCompra(objConexion, lstDetalleCompra, transaction1, objMaestroCompra.agenregistro, objMaestroCompra.numfechaing, objMaestroCompra.numero, objMaestroCompra.cliregistro)
                    End If
                    'If intTipoCompra <> 9 And intTipoCompra <> 10 Then
                    If intTipoCompra <> ENTipoCompra.COMPRA_CONSULTAR_CONTADO And intTipoCompra <> ENTipoCompra.COMPRA_CONSULTAR_CREDITO Then
                        IngresaMovimientoProducto(objConexion, lstDetalleCompra, transaction1, objMaestroCompra, tipoMov)
                    End If

                    transaction1.Commit()
                Catch ex As Exception
                    sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
                    objError.Clase = NombreClase
                    objError.Metodo = sNombreMetodo
                    objError.descripcion = ex.Message.ToString()
                    SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
                    SDError.IngresarError(objError)
                    Try
                        If transaction1 IsNot Nothing Then
                            transaction1.Rollback()
                        End If

                    Catch ex2 As Exception
                        connection1.Close()
                    End Try

                    Throw ex
                End Try
                If connection1 IsNot Nothing Then
                    If connection1.State = ConnectionState.Open Then
                        connection1.Close()
                    End If
                End If
            End Using
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Function ObtieneCompraxNumeroDT(ByVal pnRegistroAgencia As Integer, ByVal psNumeroCompra As String, ByVal pnTipoCompra As Integer, ByVal IdProveedor As Integer) As DataTable
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ExtraerCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pnRegistroAgencia, psNumeroCompra, pnTipoCompra, IdProveedor)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return SUFunciones.ObtieneDataTableDeDataSet(objDbSistemaGerencial.ExecuteDataSet(dbCommand))
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneCompraxNumero(ByVal pnRegistroAgencia As Integer, ByVal psNumeroCompra As String, ByVal pnTipoCompra As Integer, ByVal IdProveedor As Integer) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ExtraerCompraParaDevolucion"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pnRegistroAgencia, psNumeroCompra, pnTipoCompra, IdProveedor)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ValidaCompraAImportar(ByVal psNumeroCompra As String) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "spValidaCompraImportar"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, psNumeroCompra)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function VerificaRegistrosAExportarCompras(ByVal pnFechaInicio As Integer, ByVal pnFechaFin As Integer, ByVal pnIdRegistro As Integer) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "VerificaRegistrosAExportarCompras"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pnFechaInicio, pnFechaFin, pnIdRegistro)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ImportarCompra(ByVal pnAccion As Integer) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ImportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pnAccion)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneRegistrosAImportar() As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ObtieneRegistrosAImportar"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneRegistroAImportarxId(ByVal pnId As Integer) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ObtieneRegistrosAImportarxID"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Sub IngresaImportacionEnTablaTemporal(ByVal psNombreArchivoAlmacenar As String, ByVal Fecha As String, ByVal FechaNum As Integer, ByVal IdUsuario As Integer)
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "IngresaArchivoImportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, psNombreArchivoAlmacenar, Fecha, FechaNum, IdUsuario)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            objDbSistemaGerencial.ExecuteNonQuery(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Sub IngresaRegistroDetalleEnTablaTemporalAImportarCompra(ByVal pvbigintRegistro As Long, ByVal pvsNumero As String, ByVal pvnNumfechaing As Int64, ByVal pvsFechaingreso As String,
                                                                    ByVal pvsVendcodigo As String, ByVal pvsClicodigo As String, ByVal pvsClinombre As String, ByVal pvnSubtotal As Double,
                                                                    ByVal pvnImpuesto As Double, ByVal pvnRetencion As Double, ByVal pvnTotal As Double, ByVal pvsCodusuario As String,
                                                                    ByVal pvnAgencodigo As Int16, ByVal pvnStatus As Int16, ByVal pvnImpreso As Int16, ByVal pvnTipoCompra As Int16,
                                                                    ByVal pvnDiascredito As Int16, ByVal pvnNumfechaanul As Int64, ByVal pvsProdcodigo As String, ByVal pvsProddescrip As String,
                                                                    ByVal pvnCantidad As Double, ByVal pvnPrecio As Double, ByVal pvnValor As Double, ByVal pvnIva As Double,
                                                                    ByVal pvnEsBonificacion As Int16, ByVal pvsNumeroLote As String, ByVal pvsFechaVencimientoNum As String, ByVal pvnIdProveedor As Int64,
                                                                    ByVal pvnRegistrodet As Int16, ByVal pvsRegistroerror As String)
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "IngresaRegistroEnTablaTemporalAImportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pvbigintRegistro, pvsNumero, pvnNumfechaing, pvsFechaingreso, pvsVendcodigo, pvsClicodigo, pvsClinombre,
                                                                       pvnSubtotal, pvnImpuesto, pvnRetencion, pvnTotal, pvsCodusuario, pvnAgencodigo, pvnStatus, pvnImpreso,
                                                                       pvnTipoCompra, pvnDiascredito, pvnNumfechaanul, pvsProdcodigo, pvsProddescrip, pvnCantidad, pvnPrecio,
                                                                       pvnValor, pvnIva, pvnEsBonificacion, pvsNumeroLote, pvsFechaVencimientoNum, pvnIdProveedor, pvnRegistrodet,
                                                                       pvsRegistroerror)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            objDbSistemaGerencial.ExecuteNonQuery(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Sub LimpiaTablaTemporalDeImportacion()
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "LimpiaTablaArchivoImportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            objDbSistemaGerencial.ExecuteNonQuery(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Function ObtieneRegistroDeTablaTemporalDeImportacion(ByVal psNombreArchivo As String) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ObtieneRegistrosArchivoAImportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, psNombreArchivo)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ConsultaExportarCompra(ByVal pnFechaInicio As Integer, ByVal pnFechaFin As Integer, ByVal pnIdRegistro As Integer) As IDataReader
        Dim objDbSistemaGerencial As Database = Nothing
        Dim sp As String = "ConsultaExportarCompra"
        Dim dbCommand As DbCommand = Nothing
        Try
            objDbSistemaGerencial = Coneccion.CrearObjectoBaseDatos()
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, pnFechaInicio, pnFechaFin, pnIdRegistro)
            sSentenciaSql = String.Empty
            sSentenciaSql = SUFunciones.ObtieneSentenciaSQL(dbCommand)
            Return objDbSistemaGerencial.ExecuteReader(dbCommand)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.Sentencia = sSentenciaSql
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
End Class
