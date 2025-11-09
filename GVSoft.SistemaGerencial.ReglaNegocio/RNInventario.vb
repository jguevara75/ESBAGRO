Imports System.Data
Imports System.Data.Common
Imports System.Data.SqlClient
Imports GVSoft.SistemaGerencial.AccesoDatos
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades

Public Class RNInventario
    Private Shared sSentenciaSql = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared NombreClase As String = "RNInventario"

    Public Shared Sub CargarComboMovimientosActivos(ByVal ComboMovimientos As System.Windows.Forms.ComboBox)
        Dim dtDatos As DataTable
        Try
            dtDatos = ADInventario.ObtieneMovimientosActivos()
            ComboMovimientos.DataSource = dtDatos
            ComboMovimientos.DisplayMember = "Descripcion"
            ComboMovimientos.ValueMember = "IdMovimientoInventario"
            '  ComboMovimientos.SelectedValue = 0
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
            'Return Nothing
        End Try
    End Sub
    Public Shared Function ObtieneEncabezadoTrasladosXFecha(ByVal FechaIncial As Integer, ByVal FechaFinal As Integer, ByVal IdAgencia As Integer) As DataTable
        Dim clsADRecibos As New ADRecibos()
        Dim NumeroArqueo As Integer = 0
        Dim sNumeroArqueo As String = String.Empty
        Try
            Return ADInventario.ObtieneEncabezadoTrasladosXFecha(FechaIncial, FechaFinal, IdAgencia)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
            Return Nothing
        End Try
    End Function

    Public Shared Sub IngresaTransaccionPedidos(ByVal objPedidos As SEMaestroPedidos, ByVal lstPedidosDet As List(Of SEDetallePedidos), ByVal Serie As String)
        Try
            ADInventario.IngresaTransaccionPedidos(objPedidos, lstPedidosDet, Serie)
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

    Public Shared Function ObtieneNumeroPedido(ByVal RegistroAgencia As Int16, ByVal Serie As String, ByVal TipoFact As Integer) As String
        Dim clsADRecibos As New ADRecibos()
        Dim NumeroPedido As Integer = 0
        Dim sNumeroPedido As String = String.Empty
        Try
            NumeroPedido = ADInventario.ObtieneNumeroPedido(RegistroAgencia, Serie, TipoFact)
            'sNumeroProforma = Format(NumeroProforma + 1, "000000000000")
            sNumeroPedido = Format(NumeroPedido + 1, "0000000")

            Return sNumeroPedido
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Return Nothing
        End Try
    End Function


    Public Shared Function ExtraerPedidoXNumeroPedido(ByVal strNumeroFact As String) As IDataReader
        Try
            Return ADInventario.ExtraerPedidoXNumeroPedido(strNumeroFact)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Return Nothing
        End Try
    End Function

    Public Shared Function ObtieneDetalleProductosPedidos(ByVal strNumeroPedido As String) As IDataReader
        Try
            Return ADInventario.ObtieneDetalleProductosPedidos(strNumeroPedido)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Return Nothing
        End Try
    End Function

    Public Shared Function ObtieneDetalleProformasAFacturar(ByVal strNumeroPedido As String) As IDataReader
        Try
            Return ADInventario.ObtieneDetalleProformasAFacturar(strNumeroPedido)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Return Nothing
        End Try
    End Function

    Public Shared Sub IngresaProductoMovimiento(ByVal pnIdRegistro As Integer, ByVal pnFechaNum As Integer, ByVal pnTiempoNum As Integer,
                                                ByVal pnIdAgencia As Integer, ByVal pnIdProducto As Integer, ByVal psFecha As String,
                                               ByVal psDocumento As String, ByVal psTipoMovimiento As String, ByVal psMoneda As String,
                                               ByVal pnMontoFactura As Double, ByVal pnCantidad As Integer, ByVal pnMontoCosto As Double,
                                                ByVal pnSaldo As Double, ByVal psDebe As String, ByVal psHaber As String, ByVal pnUsuario As Integer,
                                                ByVal pnCantidadConversion As Double, ByVal pnIdProductoConversion As Integer, ByVal pnIdAgenciaConversion As Integer,
                                                ByVal pnOrigen As Integer, ByVal pdFechaVencimiento As String, ByVal psNumeroLote As String,
                                                ByVal psDescripcion As String, ByVal pnIdProveedor As Integer)
        Try
            ADInventario.IngresaProductoMovimiento(pnIdRegistro, pnFechaNum, pnTiempoNum, pnIdAgencia, pnIdProducto, psFecha, psDocumento, psTipoMovimiento, psMoneda,
                                                 pnMontoFactura, pnCantidad, pnMontoCosto, pnSaldo, psDebe, psHaber, pnUsuario, pnCantidadConversion, pnIdProductoConversion,
                                                 pnIdAgenciaConversion, pnOrigen, pdFechaVencimiento, psNumeroLote,
                                                psDescripcion, pnIdProveedor)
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
End Class
