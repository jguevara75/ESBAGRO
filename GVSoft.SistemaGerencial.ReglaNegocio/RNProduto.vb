Imports System.Data
Imports System.Data.Common
Imports System.Data.SqlClient
Imports GVSoft.SistemaGerencial.AccesoDatos
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades

Public Class RNProduto
    Private Shared sSentenciaSql = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared NombreClase As String = "RNProduto"

    Public Shared Function ObtieneDetalleProducto(ByVal IdProducto As Integer, ByVal IdAgencia As Integer) As IDataReader

        Try
            Return ADProducto.ObtieneDetalleProducto(IdProducto, IdAgencia)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function UbicarProductoFacturaVenta(ByVal IdAgencia As Integer, ByVal psCodigo As String) As IDataReader

        Try
            Return ADProducto.UbicarProductoFacturaVenta(IdAgencia, psCodigo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function


    Public Shared Function ObtieneCantidadProductoDeFechaVencimientoNumeroLote(ByVal pnIdAgencia As Integer, ByVal pnIdProducto As Integer, ByVal pnCantidadAFacturar As Double) As IDataReader

        Try
            Return ADProducto.ObtieneCantidadProductoDeFechaVencimientoNumeroLote(pnIdAgencia, pnIdProducto, pnCantidadAFacturar)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function UbicarProductoParaProducto(ByVal psCodigo As String) As IDataReader
        Try
            Return ADProducto.UbicarProductoParaProducto(psCodigo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function


    Public Shared Function UbicarProducto(ByVal psCodigo As String) As IDataReader
        Try
            Return ADProducto.UbicarProducto(psCodigo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function UbicarProductoParaInventario(ByVal psCodigo As String) As IDataReader
        Try
            Return ADProducto.UbicarProductoParaInventario(psCodigo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ExtraerInventarioTraslado(ByVal IdAgencia As Integer, ByVal strNumeroFact As String, ByVal TipoFactura As Integer) As IDataReader

        Try
            Return ADProducto.ExtraerInventarioTraslado(IdAgencia, strNumeroFact, TipoFactura)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function UbicarMovimientoInventarioTraslado(ByVal IdAgencia As Integer, ByVal strNumeroFact As String) As IDataReader

        Try
            Return ADProducto.UbicarMovimientoInventarioTraslado(IdAgencia, strNumeroFact)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Sub IngresaTransaccionTraslado(ByVal objMovInventario As SEMovimientoInventarioEnc, ByVal lstMovInventarioDet As List(Of SEMovimientoInventarioDet), ByVal intTipoFactura As Integer)
        Try
            ADProducto.IngresaTransaccionTraslado(objMovInventario, lstMovInventarioDet, intTipoFactura)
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

    Public Shared Function ObtenerCamposImportarCorreccionIF(ByVal CodProducto As String, ByVal CodAgencia As String, ByVal Cantidad As Double) As IDataReader

        Try
            Return ADProducto.ObtenerCamposImportarCorreccionIF(CodProducto, CodAgencia, Cantidad)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Sub IngresaMovimientoCorreccionIF(ByVal IdMov As Integer, ByVal NumFecha As Integer, ByVal NumTiempo As Integer,
                                                    ByVal IdAgencia As Integer, ByVal IdProducto As Integer, ByVal strFech As String,
                                                    ByVal strDoc As String, ByVal strTipoMov As String, ByVal strMoneda As String,
                                                    ByVal Total As Double, ByVal Cantidad As Double, ByVal Costo As Double, ByVal Saldo As Double,
                                                    ByVal strDebe As String, ByVal strHaber As String, ByVal IdUser As Integer, ByVal CantConv As Double,
                                                    ByVal IdProdConv As Integer, ByVal IdAgenConv As Integer, ByVal Origen As Integer)

        Try
            ADProducto.IngresaMovimientoCorreccionIF(IdMov, NumFecha, NumTiempo, IdAgencia, IdProducto, strFech,
                                                         strDoc, strTipoMov, strMoneda, Total, Cantidad, Costo, Saldo, strDebe,
                                                         strHaber, IdUser, CantConv, IdProdConv, IdAgenConv, Origen)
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

    Public Shared Function IngresaProducto(ByVal pnIdRegistro As Integer, ByVal psCodigoProducto As String, ByVal psDescripcionProducto As String,
                                                        ByVal pnIdClase As Integer, ByVal pnIdSubClase As Integer, ByVal pnIdUnidad As Integer,
                                                        ByVal pnIdEmpaque As Integer, ByVal pnPrecioCostoUSD As Double, ByVal pnPrecioCostoCOR As Double,
                                                        ByVal pnPrecioVentaPublicoCOR As Double, ByVal pnPrecioVentaDistribuidorCOR As Double,
                                                        ByVal pnPrecioVentaPublicoUSD As Double, ByVal pnPrecioVentaDistribuidorUSD As Double,
                                                        ByVal pnIdImpuesto As Integer, ByVal pnIdEstado As Integer, ByVal pnVerificar As Integer,
                                                        ByVal pnIdProveedor As Integer, ByVal pnPrecioMinimoVenta As Double, ByVal pnPrcPrecioVentaPublico As Double,
                                                        ByVal pnPrcPrecioVentaDistribuidor As Double, ByVal pnPrecioMinimoVentaUSD As Double, ByVal pnPrcPrecioMinimo As Double) As IDataReader

        Try
            Return ADProducto.IngresaProducto(pnIdRegistro, psCodigoProducto, psDescripcionProducto, pnIdClase, pnIdSubClase, pnIdUnidad,
                                       pnIdEmpaque, pnPrecioCostoUSD, pnPrecioCostoCOR, pnPrecioVentaPublicoCOR, pnPrecioVentaDistribuidorCOR,
                                       pnPrecioVentaPublicoUSD, pnPrecioVentaDistribuidorUSD, pnIdImpuesto, pnIdEstado, pnVerificar,
                                       pnIdProveedor, pnPrecioMinimoVenta, pnPrcPrecioVentaPublico, pnPrcPrecioVentaDistribuidor, pnPrecioMinimoVentaUSD, pnPrcPrecioMinimo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneProductosTodos() As DataTable
        Try
            Return ADProducto.ObtieneProductosTodos()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Sub CargarComboProducto(ByVal ComboProducto As DevComponents.DotNetBar.Controls.ComboBoxEx)
        Dim drProducto As DataRow = Nothing
        Dim dtProducto As DataTable = Nothing
        Try
            dtProducto = ADProducto.ObtieneProductosTodos()
            drProducto = dtProducto.NewRow()
            drProducto("Registro") = 0
            drProducto("Descripcion") = "<Seleccione Producto>"
            dtProducto.Rows.Add(drProducto)

            ComboProducto.DataSource = dtProducto
            ComboProducto.DisplayMember = "Descripcion"
            ComboProducto.ValueMember = "Registro"
            ComboProducto.SelectedValue = 0
        Catch ex As Exception
            'MessageBox.Show("Error al cargar Datos " + ex.Message(), "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Throw ex
            Return
        End Try
    End Sub
    Public Shared Function ObtienePrecionMinimo(ByVal CodigoProducto As String) As Double
        Try
            Return ADProducto.ObtienePrecioMinimoxCodigo(CodigoProducto)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneExistenciaActualProductoxCodigo(ByVal psCodigoProducto As String, ByVal pnIdAgencia As Integer, ByVal pnFechaVencimientoNum As Integer, ByVal psNumeroLote As String) As Double
        'Dim dtProducto As DataTable = Nothing
        Dim lnExistenciaActual As Double = 0
        Try
            lnExistenciaActual = ADProducto.ObtieneExistenciaActualProductoxCodigo(psCodigoProducto, pnIdAgencia, pnFechaVencimientoNum, psNumeroLote)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
        Return lnExistenciaActual
    End Function
    Public Shared Function ObtieneExistenciaActualProducto(ByVal pnIdProducto As Integer, ByVal pnIdAgencia As Integer, ByVal pnFechaVencimientoNum As Integer, ByVal psNumeroLote As String) As Double
        'Dim dtProducto As DataTable = Nothing
        Dim lnPrecioCostoAFacturar As Decimal = 0
        Try
            lnPrecioCostoAFacturar = ADProducto.ObtieneExistenciaActualProducto(pnIdProducto, pnIdAgencia, pnFechaVencimientoNum, psNumeroLote)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
        Return lnPrecioCostoAFacturar
    End Function
    Public Shared Function ObtienePrecioCostoxMoneda(ByVal CodigoProducto As String, ByVal pnIdMoneda As Integer) As Double
        'Dim dtProducto As DataTable = Nothing
        Dim lnPrecioCostoAFacturar As Decimal = 0
        Try
            lnPrecioCostoAFacturar = ADProducto.ObtienePrecioCostoxCodigoYMoneda(CodigoProducto, pnIdMoneda)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
        Return lnPrecioCostoAFacturar
    End Function

    Public Shared Function ObtienePrecioMinimoCodigoxMoneda(ByVal CodigoProducto As String, ByVal pnIdMoneda As Integer) As Double
        'Dim dtProducto As DataTable = Nothing
        Dim lnPrecioMinimoAFacturar As Decimal = 0
        Try
            lnPrecioMinimoAFacturar = ADProducto.ObtienePrecioMinimoxCodigoYMoneda(CodigoProducto, pnIdMoneda)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
        Return lnPrecioMinimoAFacturar
    End Function
    Public Shared Function UbicarPrecio(ByVal pnIdProducto As Integer, ByVal pnIdIndex As Integer, ByVal pnIdTipoFactura As Integer, ByVal pnIdAgencia As Integer) As IDataReader

        Try
            Return ADProducto.UbicarPrecio(pnIdProducto, pnIdIndex, pnIdTipoFactura, pnIdAgencia)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneDetalleExistenciaProductos(ByVal pnIdAgencia As Integer, ByVal psCodigoProducto As String) As DataTable
        Try
            Return ADProducto.ObtieneDetalleExistenciaProductos(pnIdAgencia, psCodigoProducto)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
End Class
