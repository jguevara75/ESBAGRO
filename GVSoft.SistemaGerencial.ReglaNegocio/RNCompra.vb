Imports GVSoft.SistemaGerencial.AccesoDatos
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades
Imports System.Data.Common
Public Class RNCompra
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreSeguridad As String = "RNCompra"

    ''' <summary>
    ''' Obtiene todos los cheques activos 
    ''' </summary>
    ''' <retorna>Un Objecto base de datos</retorna>
    Public Shared Function ValidarCompraSinRecibo(ByVal psNumeroCompra As String, ByVal pnProveedor As Integer) As Double
        Try
            Return SUConversiones.ConvierteADouble(ADCompra.ValidarCompraSinRecibo(psNumeroCompra, pnProveedor))
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Return Nothing
        End Try
    End Function

    Public Shared Sub IngresaTransaccionCompra(ByVal objMaestroCompra As SEEncabezadoCompra, ByVal lstDetalleCompra As List(Of SEDetalleCompra), ByVal intTipoCompra As Integer)
        Try
            ADCompra.IngresaTransaccionCompra(objMaestroCompra, lstDetalleCompra, intTipoCompra)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub
    Public Function ObtieneCompraxNumeroDT(ByVal pnRegistroAgencia As Integer, ByVal psNumeroCompra As String, ByVal pnTipoCompra As Integer, ByVal IdProveedor As Integer) As DataTable
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ObtieneCompraxNumeroDT(pnRegistroAgencia, psNumeroCompra, pnTipoCompra, IdProveedor)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneCompraxNumero(ByVal pnRegistroAgencia As Integer, ByVal psNumeroCompra As String, ByVal pnTipoCompra As Integer, ByVal IdProveedor As Integer) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ObtieneCompraxNumero(pnRegistroAgencia, psNumeroCompra, pnTipoCompra, IdProveedor)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function VerificaRegistrosAExportarCompras(ByVal pnFechaInicio As Integer, ByVal pnFechaFin As Integer, ByVal pnIdRegistro As Integer) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.VerificaRegistrosAExportarCompras(pnFechaInicio, pnFechaFin, pnIdRegistro)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ConsultaExportarCompra(ByVal pnFechaInicio As Integer, ByVal pnFechaFin As Integer, ByVal pnIdRegistro As Integer) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ConsultaExportarCompra(pnFechaInicio, pnFechaFin, pnIdRegistro)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ImportarCompra(ByVal pnAccion As Integer) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ImportarCompra(pnAccion)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneRegistrosAImportar() As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ObtieneRegistrosAImportar()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ObtieneRegistrosAImportarxId(ByVal pnId As Integer) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ObtieneRegistroAImportarxId(pnId)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Sub IngresaImportacionEnTablaTemporal(ByVal psNombreArchivoAlmacenar As String, ByVal Fecha As String, ByVal FechaNum As Integer, ByVal IdUsuario As Integer)
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            clCompra.IngresaImportacionEnTablaTemporal(psNombreArchivoAlmacenar, Fecha, FechaNum, IdUsuario)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Sub LimpiaTablaTemporalDeImportacion()
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            clCompra.LimpiaTablaTemporalDeImportacion()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Sub IngresaRegistroDetalleEnTablaTemporalAImportarCompra(ByVal pvbigintRegistro As Long, ByVal pvsNumero As String, ByVal pvnNumfechaing As Integer, ByVal pvsFechaingreso As String,
                                                                    ByVal pvsVendcodigo As String, ByVal pvsClicodigo As String, ByVal pvsClinombre As String, ByVal pvnSubtotal As Double,
                                                                    ByVal pvnImpuesto As Double, ByVal pvnRetencion As Double, ByVal pvnTotal As Double, ByVal pvsCodusuario As String,
                                                                    ByVal pvnAgencodigo As Byte, ByVal pvnStatus As Integer, ByVal pvnImpreso As Integer, ByVal pvnTipoCompra As Integer,
                                                                    ByVal pvnDiascredito As Integer, ByVal pvnNumfechaanul As Integer, ByVal pvsProdcodigo As String, ByVal pvsProddescrip As String,
                                                                    ByVal pvnCantidad As Double, ByVal pvnPrecio As Double, ByVal pvnValor As Double, ByVal pvnIva As Double,
                                                                    ByVal pvnEsBonificacion As Integer, ByVal pvsNumeroLote As String, ByVal pvsFechaVencimientoNum As String, ByVal pvnIdProveedor As Integer,
                                                                    ByVal pvnRegistrodet As Integer, ByVal pvsRegistroerror As String)
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            clCompra.IngresaRegistroDetalleEnTablaTemporalAImportarCompra(pvbigintRegistro, pvsNumero, pvnNumfechaing, pvsFechaingreso, pvsVendcodigo, pvsClicodigo, pvsClinombre,
                                                                       pvnSubtotal, pvnImpuesto, pvnRetencion, pvnTotal, pvsCodusuario, pvnAgencodigo, pvnStatus, pvnImpreso,
                                                                       pvnTipoCompra, pvnDiascredito, pvnNumfechaanul, pvsProdcodigo, pvsProddescrip, pvnCantidad, pvnPrecio,
                                                                       pvnValor, pvnIva, pvnEsBonificacion, pvsNumeroLote, pvsFechaVencimientoNum, pvnIdProveedor, pvnRegistrodet,
                                                                       pvsRegistroerror)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub

    Public Function ObtieneRegistroDeTablaTemporalDeImportacion(ByVal psNombreArchivo As String) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ObtieneRegistroDeTablaTemporalDeImportacion(psNombreArchivo)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function ValidaCompraAImportar(ByVal psNombreArchivo As String) As IDataReader
        Dim clCompra As ADCompra = Nothing
        Try
            clCompra = New ADCompra()
            Return clCompra.ValidaCompraAImportar(psNombreArchivo)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

End Class
