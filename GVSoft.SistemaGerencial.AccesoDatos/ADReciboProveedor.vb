Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.Data
Imports System.Data.Common
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades

Public Class ADReciboProveedor
    Private Shared sSentenciaSql As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared NombreClase As String = "ADADReciboProveedor"


    Public Shared Function IngresaReciboProveedor(ByVal objReciboProveedor As SEReciboProveedor, ByVal lstDetalleReciboProveedor As List(Of SEDetalleReciboProveedor)) As Integer
        Dim objConexion As Database = Nothing
        Dim transaction1 As DbTransaction = Nothing
        Dim IdReciboProveedor As Integer = 0
        Try
            objConexion = Coneccion.CrearObjectoBaseDatos()
            Using connection1 As DbConnection = objConexion.CreateConnection()
                connection1.Open()
                transaction1 = connection1.BeginTransaction()
                Try
                    'IdReciboProveedor = GenraUltimoConsecutivoParaArqueo(objConexion, transaction1, RegistroAgencia)
                    'IngresaMaestroArqueo(objConexion, IdCuadre, objMaestroArqueo, transaction1)
                    'IngresaDetalleInformacionMonetariaArqueo(objConexion, IdCuadre, lstDetalleInformacionMonetariaArqueo, transaction1)
                    'IngresaDetalleArqueo(objConexion, IdCuadre, lstDetalleArqueo, transaction1)
                    transaction1.Commit()
                Catch ex As Exception
                    transaction1.Rollback()
                    Throw ex
                End Try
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
        Return IdReciboProveedor
    End Function

    Public Shared Sub IngresaMaestroReciboProveedor(ByVal objDbSistemaGerencial As Database, ByVal IdCuadre As Integer, ByVal objMaestroArqueo As SECuadreCajaEncabezado, ByVal objTrans As DbTransaction)
        Dim sp As String = "IngresaMaestroCuadreCaja"
        Dim dbCommand As DbCommand = Nothing
        Try
            objMaestroArqueo.IdCuadre = IdCuadre
            dbCommand = objDbSistemaGerencial.GetStoredProcCommand(sp, objMaestroArqueo.IdCuadre, objMaestroArqueo.IdMoneda,
                                                                      objMaestroArqueo.IdUsuario, objMaestroArqueo.IdSucursal,
                                                                      objMaestroArqueo.FechaInicioCuadre, objMaestroArqueo.FechaCuadreFin,
                                                                      objMaestroArqueo.FacturaCreditoInicial, objMaestroArqueo.FacturaCreditoFinal,
                                                                      objMaestroArqueo.FacturaContadoInicial, objMaestroArqueo.FacturaContadoFinal,
                                                                      objMaestroArqueo.ReciboInicialCredito, objMaestroArqueo.ReciboFinalCredito,
                                                                      objMaestroArqueo.ReciboInicialDebito, objMaestroArqueo.ReciboFinalDebito,
                                                                      objMaestroArqueo.SaldoInicial, objMaestroArqueo.MontoTotalVentas,
                                                                      objMaestroArqueo.MontoTotalRecibos, objMaestroArqueo.MontoGastos,
                                                                      objMaestroArqueo.MontoDepositos, objMaestroArqueo.MontoTotalDineroCaja, objMaestroArqueo.TotalIngresos,
                                                                      objMaestroArqueo.TotalEgresos, objMaestroArqueo.SaldoFinal,
                                                                      objMaestroArqueo.Tasa, objMaestroArqueo.Observacion,
                                                                      objMaestroArqueo.IdEstado, objMaestroArqueo.IdUsuarioIngresa, objMaestroArqueo.IdUltimoCuadre)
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

End Class
