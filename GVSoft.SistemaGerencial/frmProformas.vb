Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports GVSoft.SistemaGerencial.Utilidades
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports System.Reflection
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports System.Collections.Generic
Imports DevComponents.DotNetBar
Imports DevComponents.AdvTree
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors.DateTimeAdv


Public Class frmProformas
    Dim sSerie As String = String.Empty
    Dim inExisteFactura As Integer = 0
    Dim IndicaDebeBuscar As Boolean = True
    Dim strUnidad As String
    Dim strFacturas As String
    Dim strDescrip As String
    Dim strNumeroProforma As String = String.Empty
    Dim intImpuesto As Integer
    Dim intImprimir As Integer
    Dim intRow, intCol As Integer
    Dim lngRegistro2 As Long
    Dim IndicaImprimir As Integer = 0
    Public txtCollection As New Collection
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmProformas"


    Private Sub frmProformas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim frmNew As New frmEscogerAgencia

        intDiaFact = 0
        strMesFact = ""
        lngYearFact = 0
        strVendedor = ""
        strNumeroFact = ""
        strCodCliFact = ""
        strClienteFact = ""

        'Me.Top = 0
        'Me.Left = 0
        strUnidad = ""
        strDescrip = ""
        lngRegistro = 0
        intImprimir = 0
        txtCollection.Add(txtNumeroFactura)
        txtCollection.Add(txtDias)
        txtCollection.Add(txtVence)
        txtCollection.Add(txtNombreVendedor)
        'txtCollection.Add(txtNombreCliente)
        txtCollection.Add(txtProducto)
        txtCollection.Add(txtCantidad)
        txtCollection.Add(txtPrecio)
        txtCollection.Add(txtSubTotal)
        txtCollection.Add(txtImpVenta)
        txtCollection.Add(txtRetencion)
        txtCollection.Add(txtTotal)
        txtCollection.Add(txtNumeroVendedor)
        txtCollection.Add(txtNumeroCliente)
        txtCollection.Add(txtDepartamento)
        txtCollection.Add(txtNegocio)
        CargaTipoPrecio()
        UbicarAgencia(lngRegUsuario)
        If (lngRegAgencia = 0) Then
            lngRegAgencia = 0
            frmNew.ShowDialog()
            If lngRegAgencia = 0 Then
                MsgBox("No escogio una agencia en que trabajar.", MsgBoxStyle.Critical)
            End If
        End If

        Limpiar()
        Label16.Visible = False
        Label18.Text = 0 'intTipoFactura
        Label19.Text = lngRegAgencia
        ObtieneSeriexAgencia()
        ObtieneVendedorPorDefecto()
        ObtengoDatosListadoAyuda()

    End Sub

    Sub ObtieneSeriexAgencia()
        Dim IndicaObtieneRegistro As Integer = 0
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        ddlSerie.SelectedItem = -1
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        strQuery = ""
        'If intTipoFactura = 1 Or intTipoFactura = 2 Or intTipoFactura = 3 Or intTipoFactura = 7 Or intTipoFactura = 9 Then
        '    'strQuery = "Select a.IdSerie, Descripcion From catSerieFactura  a,tbl_ultimonumero b where Activo=1 and b.agenregistro =" & lngRegAgencia & " and a.IdSerie = b.IdSerie and Contado >0"
        strQuery = "ObtieneSerieParametros " & lngRegAgencia & ",1"
        'End If
        'If intTipoFactura = 4 Or intTipoFactura = 5 Or intTipoFactura = 6 Or intTipoFactura = 8 Or intTipoFactura = 10 Then
        '    'strQuery = "Select a.IdSerie, Descripcion From catSerieFactura  a,tbl_ultimonumero b where Activo=1 and b.agenregistro =" & lngRegAgencia & " and a.IdSerie = b.IdSerie and Credito >0"
        '    strQuery = "ObtieneSerieParametros " & lngRegAgencia & ",4"
        'End If
        If strQuery.Trim.Length > 0 Then
            ddlSerie.Items.Clear()
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                ddlSerie.Items.Add(dtrAgro2K.GetValue(0))
                IndicaObtieneRegistro = 1

            End While
        End If
        If IndicaObtieneRegistro = 1 Then
            ddlSerie.SelectedIndex = 0
        End If

        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
    End Sub

    Sub ObtieneVendedorPorDefecto()
        Dim registroVendor As Integer
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        ddlSerie.SelectedItem = -1
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        strQuery = ""
        strQuery = "Select IdVendedor From prm_agencias where registro =" & lngRegAgencia
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            registroVendor = ConvierteAInt(dtrAgro2K.GetValue(0))
            txtNumeroVendedor.Text = ConvierteAInt(dtrAgro2K.GetValue(0))
        End While
        dtrAgro2K.Close()
        strQuery = ""
        strQuery = "Select registro,codigo,nombre From prm_vendedores where registro =" & registroVendor
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            txtVendedor.Text = dtrAgro2K.GetValue(1)
            txtNombreVendedor.Text = dtrAgro2K.GetValue(2)
        End While

        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
    End Sub

    Private Sub CargaTipoPrecio()
        ddlTipoPrecio.Items.Add(New ListItem("Precio venta publico", 0))
        ddlTipoPrecio.Items.Add(New ListItem("Precio venta distribuidor", 1))
        ddlTipoPrecio.Items.Add(New ListItem("Precio costo", 2))
    End Sub

    Sub Limpiar()

        DPkFechaFactura.Value = Now
        intIncr = 0
        For intIncr = 1 To 6
            txtCollection.Item(intIncr).Text = ""
        Next intIncr
        intIncr = 0
        For intIncr = 7 To 12
            txtCollection.Item(intIncr).Text = "0.00"
        Next intIncr
        For intIncr = 13 To txtCollection.Count
            txtCollection.Item(intIncr).Text = "0"
        Next intIncr
        For intIncr = 0 To 25
            For intIncr2 = 0 To 6
                arrCredito(intIncr, intIncr2) = ""
            Next intIncr2
        Next intIncr
        For intIncr = 0 To 25
            For intIncr2 = 0 To 6
                arrContado(intIncr, intIncr2) = ""
            Next intIncr2
        Next intIncr
        txtDias.Text = "10"
        txtVendedor.Text = String.Empty
        txtCliente.Text = String.Empty
        txtDireccion.Text = String.Empty
        txtNombreCliente.Text = String.Empty
        txtVence.Text = Format(DateSerial(Year(DPkFechaFactura.Value), Month(DPkFechaFactura.Value), Format(DPkFechaFactura.Value, "dd") + CInt(txtDias.Text)), "dd-MMM-yyyy")
        ddlRetencion.SelectedIndex = 0
        ddlSerie.SelectedIndex = -1
        If intFechaCambioFactura > 0 Then
            ddlTipoPrecio.SelectedIndex = 2
        Else
            ddlTipoPrecio.SelectedIndex = 0
        End If
        DPkFechaFactura.Focus()
        Select Case intTipoFactura
            Case 1, 2, 3, 7, 9 : Label3.Visible = False : Label4.Visible = False : txtDias.Visible = False : txtVence.Visible = False
                txtCliente.Visible = False : txtNombreCliente.ReadOnly = False : txtNombreCliente.Width = 280 : txtNombreCliente.Location = New Point(419, 48)
            Case 4, 5, 6, 8, 10 : Label3.Visible = True : Label4.Visible = True : txtDias.Visible = True : txtVence.Visible = True
        End Select
        Select Case intTipoFactura
            Case 1, 4 'ObtieneSeriexAgencia() ': txtNumeroFactura.Text = ExtraerNumeroFactura(lngRegAgencia, intTipoFactura, ddlSerie.SelectedItem)
            Case 2, 3, 5, 6 : BloquearCampos()
            Case 7, 8 : txtNumeroFactura.ReadOnly = False
            Case 9, 10 : BloquearCampos() : txtNumeroFactura.ReadOnly = False
        End Select

        dgvDetalle.Rows.Clear()
        DPkFechaFactura.Focus()
        ObtieneSeriexAgencia()
        ObtieneVendedorPorDefecto()
    End Sub

    Sub Limpiar2()

        txtProducto.Text = ""
        txtCantidad.Text = "0"
        txtPrecio.Text = "0.00"
        'If intFechaCambioFactura > 0 Then
        '    ddlTipoPrecio.SelectedIndex = 2
        'Else
        '    ddlTipoPrecio.SelectedIndex = 0
        'End If
        txtCantidad.Focus()

    End Sub

    Sub BloquearCampos()

        For intIncr = 1 To txtCollection.Count - 1
            txtCollection.Item(intIncr).readonly = True
        Next
        DPkFechaFactura.Enabled = False
        ddlRetencion.Enabled = False
        ddlTipoPrecio.Enabled = False
        txtVendedor.ReadOnly = True
        txtCliente.ReadOnly = False
        If intTipoFactura = 3 Or intTipoFactura = 6 Then
            txtNumeroFactura.ReadOnly = False
            'txtSerie.ReadOnly = False
        End If

    End Sub

    Function UbicarProducto(ByVal strDato As String) As Boolean

        strDescrip = ""
        strUnidad = ""
        lngRegistro = 0
        intImpuesto = 0
        strQuery = ""
        strQuery = "Select P.Descripcion, U.Codigo, P.Registro, P.Impuesto from prm_Productos P, prm_Unidades U "
        strQuery = strQuery + "Where P.Codigo = '" & strDato & "' AND P.RegUnidad = U.Registro AND P.Estado = 0"
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            strDescrip = dtrAgro2K.GetValue(0)
            strUnidad = dtrAgro2K.GetValue(1)
            lngRegistro = dtrAgro2K.GetValue(2)
            intImpuesto = dtrAgro2K.GetValue(3)
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
        If lngRegistro = 0 Then
            UbicarProducto = False
            Exit Function
        End If
        UbicarProducto = True

    End Function

    Function UbicarVendedor(ByVal strDato As String) As Boolean

        txtNumeroVendedor.Text = "-1"
        strQuery = ""
        strQuery = "Select Nombre, Registro from prm_Vendedores Where Codigo = '" & txtVendedor.Text.Trim() & "' "
        If intTipoFactura = 9 Or intTipoFactura = 10 Then
            strQuery = strQuery + "And registro <> -1"
        Else
            strQuery = strQuery + "And Estado = 0 And registro <> -1"
        End If
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        UbicarVendedor = False
        While dtrAgro2K.Read
            txtNombreVendedor.Text = dtrAgro2K.GetValue(0)
            txtNumeroVendedor.Text = dtrAgro2K.GetValue(1)
            UbicarVendedor = True
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
        'If txtNumeroVendedor.Text = "0" Then
        '    UbicarVendedor = False
        '    Exit Function
        'End If
        'UbicarVendedor = True

    End Function

    Function UbicarCliente(ByVal strDato As String) As Boolean

        strDirecFact = ""
        txtNumeroCliente.Text = "0"
        strQuery = ""
        strQuery = "Select C.nombre, C.registro, C.deptregistro, C.negregistro, C.vendregistro, "
        strQuery = strQuery + "C.direccion, C.dias_credito from prm_Clientes C Where C.Codigo = "
        strQuery = strQuery + "'" & txtCliente.Text & "' AND C.Estado = 0"
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            txtNombreCliente.Text = dtrAgro2K.GetValue(0)
            txtNumeroCliente.Text = dtrAgro2K.GetValue(1)
            txtDepartamento.Text = dtrAgro2K.GetValue(2)
            txtNegocio.Text = dtrAgro2K.GetValue(3)
            ''txtDias.Text = dtrAgro2K.GetValue(6)
            ''txtVence.Text = Format(DateSerial(Year(DPkFechaFactura.Value), Month(DPkFechaFactura.Value), Format(DPkFechaFactura.Value, "dd") + CInt(txtDias.Text)), "dd-MMM-yyyy")
            strDirecFact = dtrAgro2K.GetValue(5)
            txtDireccion.Text = dtrAgro2K.GetValue(5)
            If intTipoFactura = 4 Or intTipoFactura = 8 Then
                If dtrAgro2K.GetValue(4) <> CInt(txtNumeroVendedor.Text) Then
                    UbicarCliente = False
                    txtVendedor.Text = ""
                    txtNombreVendedor.Text = ""
                    Exit Function
                End If
            End If
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
        If txtNumeroCliente.Text = "0" Then
            UbicarCliente = False
            Exit Function
        End If
        UbicarCliente = True

    End Function

    Sub UbicarPrecio()

        strQuery = ""
        Select Case ddlTipoPrecio.SelectedIndex
            Case 0 : strQuery = "Select (case when P.Pvpc=0 then P.Pvpu else P.Pvpc end),dbo.fnObtienePrecioCosto(P.registro) PrecioCosto from prm_Productos P Where P.Registro = " & lngRegistro & ""
            Case 1 : strQuery = "Select (case when P.Pvdc=0 then P.Pvdu else P.Pvdc end),dbo.fnObtienePrecioCosto(P.registro) PrecioCosto from prm_Productos P Where P.Registro = " & lngRegistro & ""
            Case 2 : strQuery = "Select dbo.fnObtienePrecioCosto(P.registro),dbo.fnObtienePrecioCosto(P.registro) from prm_Productos P Where P.Registro = " & lngRegistro & ""
        End Select
        
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            txtPrecio.Text = dtrAgro2K.GetValue(0)
            txtPrecioCosto.Text = dtrAgro2K.GetValue(1)
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()

    End Sub

    Private Sub ObtengoDatosListadoAyuda()

        If blnUbicar = True Then
            blnUbicar = False
            If strUbicar <> "" Then
                Select Case intListadoAyuda
                    Case 1 : txtVendedor.Text = strUbicar : UbicarVendedor(txtVendedor.Text)
                        If txtCliente.Visible = True Then
                            txtCliente.Focus()
                        Else
                            txtNombreCliente.Focus()
                        End If
                    Case 2 : txtCliente.Text = strUbicar : UbicarCliente(txtCliente.Text)
                        If txtVendedor.Text = "" Then
                            MsgBox("El vendedor no está asignado a este cliente.", MsgBoxStyle.Critical, "Error de Asignación")
                            txtVendedor.Focus()
                        End If
                    Case 3 : txtProducto.Text = strUbicar : UbicarProducto(txtProducto.Text) : ddlRetencion.Focus()
                    Case 4 : txtNumeroFactura.Text = strUbicar ''ExtraerFactura()
                End Select
            End If
        End If

    End Sub

    Private Function CargarDetalleProformas() As List(Of SEDetalleProforma)
        Dim lstDetalleProf As List(Of SEDetalleProforma) = Nothing
        Dim objDetalleProf As SEDetalleProforma
        Dim i As Integer

        objDetalleProf = New SEDetalleProforma()
        lstDetalleProf = New List(Of SEDetalleProforma)
        Try
            If dgvDetalle.Rows.Count > 0 Then
                For i = 0 To dgvDetalle.Rows.Count - 1
                    objDetalleProf.IdProforma = 0
                    objDetalleProf.IdProducto = dgvDetalle.Rows(i).Cells("IdProducto").Value
                    objDetalleProf.Cantidad = dgvDetalle.Rows(i).Cells("Cantidad").Value
                    objDetalleProf.PrecioCosto = dgvDetalle.Rows(i).Cells("PrecioCosto").Value
                    objDetalleProf.Precio = dgvDetalle.Rows(i).Cells("Valor").Value
                    objDetalleProf.Valor = dgvDetalle.Rows(i).Cells("Total").Value
                    'objDetalleProf.Igv = dgvDetalle.Rows(i).Cells("Igv").Value
                    lstDetalleProf.Add(New SEDetalleProforma(objDetalleProf))
                Next
            End If
            Return lstDetalleProf
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
        End Try

    End Function

    Private Sub IngresarProforma()
        Dim objProforma As SEMaestroProforma
        Dim Resultado As Object() = New Object(4) {}
        Dim lstDetalleProforma As List(Of SEDetalleProforma) = Nothing
        Dim lsFechaInicio As String = String.Empty
        Dim lsFechaFin As String = String.Empty
        'Dim objReqCampo As Object = New Object(3) {}
        Dim objReqCampo As Object = Nothing
        Dim lnIdProforma As Integer = 0

        Try
            strNumeroProforma = txtNumeroFactura.Text

            objProforma = New SEMaestroProforma()
            objProforma.NumeroProforma = txtNumeroFactura.Text
            objProforma.NumFechaIngreso = Format(DPkFechaFactura.Value, "yyyyMMdd")
            objProforma.FechaIngreso = SUConversiones.FormateaFechaParaBD(DPkFechaFactura.Value.Day, DPkFechaFactura.Value.Month, DPkFechaFactura.Value.Year)
            objProforma.IdVendedor = ConvierteAInt(txtNumeroVendedor.Text)
            objProforma.IdCliente = ConvierteAInt(txtNumeroCliente.Text)
            objProforma.Cliente = txtNombreCliente.Text
            objProforma.Direccion = txtDireccion.Text
            objProforma.SubTotal = ConvierteADouble(txtSubTotal.Text)
            objProforma.SubTotalCosto = ConvierteADouble(txtSubTotal.Text)
            objProforma.Impuesto = ConvierteADouble(txtImpVenta.Text)
            objProforma.Retencion = ConvierteADouble(txtRetencion.Text)
            objProforma.Total = ConvierteADouble(txtTotal.Text)
            objProforma.IdUsuario = lngRegUsuario
            objProforma.IdSucursal = lngRegAgencia
            objProforma.IdEstado = 0
            objProforma.Impreso = 0
            objProforma.IdDepartamento = ConvierteAInt(txtDepartamento.Text)
            objProforma.IdNegocio = ConvierteAInt(txtNegocio.Text)
            objProforma.TipoFactura = 0
            objProforma.DiasCredito = ConvierteAInt(txtDias.Text)
            objProforma.TipoCambio = dblTipoCambio
            objProforma.NumeroArqueo = 0

            lstDetalleProforma = CargarDetalleProformas()
            If (objProforma Is Nothing) And (lstDetalleProforma Is Nothing) Then
                MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar la Proforma", " Guardar Proforma ", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            lnIdProforma = RNProforma.IngresaTransaccionProforma(lngRegAgencia, objProforma, lstDetalleProforma, ddlSerie.Text)
            MessageBoxEx.Show("Proforma Guardada exitosamente. ", " Guardar Proforma ", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Limpiar()
            Limpiar2()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar la Proforma", " Guardar Proforma ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Sub EliminarRegistroGrid()
        Dim dblCantidad As Double

        If dgvDetalle.Rows.Count > 0 Then
            intResp = MsgBox("¿Está Seguro de Eliminar el Registro?", MsgBoxStyle.YesNo + MsgBoxStyle.Critical, "Eliminación de Registros")

            If intResp = 6 Then

                dblCantidad = CDbl(dgvDetalle.CurrentRow.Cells("Cantidad").Value)
                txtSubTotal.Text = Format(CDbl(txtSubTotal.Text) - (dblCantidad * CDbl(dgvDetalle.CurrentRow.Cells("Valor").Value)), "#,##0.#0")
                If dgvDetalle.CurrentRow.Cells("Impuesto").Value = "Si" Then
                    txtImpVenta.Text = Format(CDbl(txtImpVenta.Text) - Format((CDbl(dgvDetalle.CurrentRow.Cells("Valor").Value) * dblPorcParam), "#,##0.#0"), "#,##0.#0")
                End If
                txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")
                dgvDetalle.Rows.Remove(dgvDetalle.CurrentRow)

            End If
        End If

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        If lngRegAgencia = 0 Then
            Timer1.Enabled = False
            Me.Close()
        ElseIf blnUbicar = True Then
            blnUbicar = False
            Timer1.Enabled = False
            If strUbicar <> "" Then
                Select Case intListadoAyuda
                    Case 1 : txtVendedor.Text = strUbicar : UbicarVendedor(txtVendedor.Text)
                        If txtCliente.Visible = True Then
                            txtCliente.Focus()
                        Else
                            txtNombreCliente.Focus()
                        End If
                    Case 2 : txtCliente.Text = strUbicar : UbicarCliente(txtCliente.Text)
                        If txtVendedor.Text = "" Then
                            MsgBox("El vendedor no está asignado a este cliente.", MsgBoxStyle.Critical, "Error de Asignación")
                            txtVendedor.Focus()
                        End If
                    Case 3 : txtProducto.Text = strUbicar : UbicarProducto(txtProducto.Text) : ddlRetencion.Focus()
                        'Case 4 : txtNumeroFactura.Text = strUbicar : ExtraerFactura()
                End Select
            End If
        End If

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlRetencion.SelectedIndexChanged, ddlTipoPrecio.SelectedIndexChanged

        If sender.name = "ddlRentencion" Then
            Label17.Text = CStr(Format(dblRetParam * 100, "#,##0.#0")) & "%"
            If sender.selectedindex = 0 Then
                txtRetencion.Text = "0.00"
                txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")
            ElseIf sender.selectedindex = 1 Then
                If intTipoFactura = 4 Or intTipoFactura = 8 Then
                    sender.selectedindex = 0
                Else
                    txtRetencion.Text = Format(CDbl(txtSubTotal.Text) * dblRetParam, "#,##0.#0")
                    txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")
                End If
            End If
        ElseIf sender.name = "ComboBox2" And txtProducto.Text <> "" Then
            UbicarPrecio()
        End If

    End Sub

    Private Sub TextBox5_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNombreCliente.LostFocus

        txtNombreCliente.Text = StrConv(txtNombreCliente.Text, VbStrConv.ProperCase)

    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumeroFactura.GotFocus, txtDias.GotFocus, txtVence.GotFocus, txtNombreVendedor.GotFocus, txtNombreCliente.GotFocus, txtProducto.GotFocus, txtCantidad.GotFocus, txtPrecio.GotFocus, txtVendedor.GotFocus, txtCliente.GotFocus, ddlRetencion.GotFocus, ddlTipoPrecio.GotFocus, DPkFechaFactura.GotFocus, txtCliente.GotFocus

        Dim strCampo As String = String.Empty

        Label15.Visible = False
        MenuItem5.Visible = False
        MenuItem6.Visible = False
        MenuItem7.Visible = False
        MenuItem12.Visible = False
        strCampo = ""
        Select Case sender.name.ToString
            Case "DPkFechaFactura" : strCampo = "Fecha"
            Case "txtNumeroFactura" : strCampo = "Número"
                MenuItem12.Visible = True
            Case "txtDia" : strCampo = "Días Crédito"
            Case "txtVencimiento" : strCampo = "Vencimiento"
            Case "txtVendedor" : strCampo = "Vendedor" : MenuItem12.Visible = True : MenuItem5.Visible = True : Label15.Visible = True
            Case "txtCliente" : strCampo = "Cliente"
                MenuItem12.Visible = True
                MenuItem6.Visible = True
                Label15.Visible = True
            Case "txtProducto" : strCampo = "Producto" : MenuItem12.Visible = True : MenuItem7.Visible = True : Label15.Visible = True
            Case "txtCantidad" : strCampo = "Cantidad"
            Case "TextBox8" : strCampo = "Tipo de Precio"
            Case "ddlRentencion" : strCampo = "Retención"
            Case "ddlTipoPrecio" : strCampo = "Tipo Precio"
        End Select
        UltraStatusBar1.Panels.Item(0).Text = strCampo
        UltraStatusBar1.Panels.Item(1).Text = sender.tag
        'StatusBar1.Panels.Item(0).Text = strCampo
        'StatusBar1.Panels.Item(1).Text = sender.tag
        If sender.name <> "DPkFechaFactura" Then
            sender.selectall()
        End If
        If blnUbicar Then
            ObtengoDatosListadoAyuda()
        End If
    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNumeroFactura.KeyDown, txtDias.KeyDown, txtVence.KeyDown, txtNombreVendedor.KeyDown, txtNombreCliente.KeyDown, txtProducto.KeyDown, txtCantidad.KeyDown, txtPrecio.KeyDown, txtVendedor.KeyDown, txtCliente.KeyDown, ddlRetencion.KeyDown, ddlTipoPrecio.KeyDown, ddlSerie.KeyDown, DPkFechaFactura.KeyDown, txtCliente.KeyDown, txtDireccion.KeyDown

        If e.KeyCode = Keys.Enter Then
            intTipoFactura = CInt(Label18.Text)
            lngRegAgencia = CInt(Label19.Text)
            Select Case sender.name.ToString
                Case "DPkFechaFactura" : ddlSerie.Focus()
                Case "txtNumeroFactura"
                Case "txtDias"
                    If IsNumeric(Trim(txtDias.Text)) = False Then
                        txtDias.Text = "0"
                    End If
                    txtVence.Text = Format(DateSerial(Year(DPkFechaFactura.Value), Month(DPkFechaFactura.Value), Format(DPkFechaFactura.Value, "dd") + CInt(txtDias.Text)), "dd-MMM-yyyy")
                    txtCantidad.Focus()
                Case "txtVendedor"
                    blnUbicar = False
                    If UbicarVendedor(txtVendedor.Text) = False Then
                        MsgBox("El Código de Vendedor no está registrado", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                        txtVendedor.Focus()
                        Exit Sub
                    End If
                    If txtCliente.Visible = True Then
                        txtCliente.Focus()
                    Else
                        txtNombreCliente.Focus()
                    End If
                Case "txtCliente"
                    blnUbicar = False
                    If UbicarCliente(txtCliente.Text) = False Then
                        MsgBox("El Código de Cliente no está registrado o el vendedor no es el asignado", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                        If txtVendedor.Text = "" Then
                            txtVendedor.Focus()
                        Else
                            txtCliente.Focus()
                        End If
                        Exit Sub
                    End If
                    txtCantidad.Focus()
                Case "txtNombreCliente" : txtDireccion.Focus()
                Case "txtDireccion" : txtCantidad.Focus()
                Case "ddlSerie" : txtNumeroFactura.Focus()
                Case "txtProducto"
                    blnUbicar = False
                    If UbicarProducto(txtProducto.Text) = False Then
                        MsgBox("El Código de Producto no está registrado", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                        txtProducto.Focus()
                        Exit Sub
                    End If
                    ddlRetencion.Focus()
                Case "txtCantidad"
                    If Trim(txtCantidad.Text) <> "0" Then
                        txtProducto.Focus()
                    End If
                Case "ddlRetencion" : Label17.Text = CStr(Format(dblRetParam * 100, "#,##0.#0")) & "%" : ddlTipoPrecio.Focus() : IIf(intFechaCambioFactura > 0, ddlTipoPrecio.SelectedIndex = 2, ddlTipoPrecio.SelectedIndex = 0) : UbicarPrecio()
                Case "ddlTipoPrecio" : UbicarPrecio() : txtPrecio.Focus()
                Case "txtPrecio"
                    If dgvDetalle.Rows.Count > 15 Then
                        MsgBox("Cantidad maxima para una factura es 16 Item", MsgBoxStyle.Critical, "Favor validar")
                        DPkFechaFactura.Focus()
                        Exit Sub
                    End If
                    If txtCantidad.Text = "" Then
                        Exit Sub
                    End If
                    If CDbl(txtCantidad.Text) > 0 Then
                        DPkFechaFactura.Focus()

                        dgvDetalle.Rows.Add(Format(CDbl(txtCantidad.Text), "####0.#0"), UCase(strUnidad), UCase(txtProducto.Text), UCase(strDescrip), IIf(intImpuesto = 0, "No", "Si"), txtPrecio.Text, Format(CDbl(txtPrecio.Text) * CDbl(txtCantidad.Text), "#,##0.#0"), lngRegistro, Format(CDbl(txtPrecioCosto.Text), "#,##0.#0"))
                        txtSubTotal.Text = Format(Format((CDbl(txtPrecio.Text) * CDbl(txtCantidad.Text)), "#,##0.#0") + CDbl(txtSubTotal.Text), "#,##0.#0")

                        If intImpuesto = 0 Then
                            txtImpVenta.Text = Format(CDbl(txtImpVenta.Text), "#,##0.#0")
                        ElseIf intImpuesto = 1 Then
                            txtImpVenta.Text = Format(Format((Format((CDbl(txtPrecio.Text) * CDbl(txtCantidad.Text)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + CDbl(txtImpVenta.Text), "#,##0.#0")
                        End If
                        If ddlRetencion.SelectedIndex = 0 Then
                            txtRetencion.Text = "0.00"
                        ElseIf ddlRetencion.SelectedIndex = 1 Then
                            txtRetencion.Text = Format(CDbl(txtSubTotal.Text) * dblRetParam, "#,##0.#0")
                        End If
                        txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")
                        Limpiar2()
                    Else
                        MsgBox("No puede vender un producto con cantidad 0.00", MsgBoxStyle.Critical, "Error de Cantidad")
                        txtCantidad.Focus()
                    End If
            End Select
        End If
    End Sub

    Private Sub DateTimePicker1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DPkFechaFactura.LostFocus

        If IndicaImprimir = 0 Then
            If cnnAgro2K.State = ConnectionState.Open Then
                cnnAgro2K.Close()
            End If
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K

            strQuery = ""
            strQuery = "Select tipo_cambio From prm_TipoCambio Where NumFecha = " & Format(DPkFechaFactura.Value, "yyyyMMdd") & " "
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                dblTipoCambio = dtrAgro2K.GetValue(0)
            End While
            dtrAgro2K.Close()
            cmdAgro2K.Connection.Close()

        End If

    End Sub

    Private Sub TextBox18_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCliente.DoubleClick, txtProducto.DoubleClick

        intListadoAyuda = 0
        If MenuItem5.Visible = True Then
            intListadoAyuda = 1
        ElseIf MenuItem6.Visible = True Then
            intListadoAyuda = 2
        ElseIf MenuItem7.Visible = True Then
            intListadoAyuda = 3
        End If
        If intListadoAyuda <> 0 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub ddlSerie_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlSerie.SelectedIndexChanged
        sSerie = ddlSerie.SelectedItem
        If sSerie Is Nothing Then
            sSerie = String.Empty
        End If

        ''If intTipoFactura = 1 Or intTipoFactura = 4 Then
        txtNumeroFactura.Text = sSerie + RNProforma.ObtieneNumeroProformaParametro(lngRegAgencia, sSerie, 0)
        ''End If
    End Sub

    Private Sub cmdiSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub cmdiLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Limpiar()
    End Sub

    Private Sub cmdVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdVendedor.Click

        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        intListadoAyuda = 1
        If intListadoAyuda = 1 Or intListadoAyuda = 2 Or intListadoAyuda = 3 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub cmdClientes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClientes.Click

        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        intListadoAyuda = 2
        If intListadoAyuda = 1 Or intListadoAyuda = 2 Or intListadoAyuda = 3 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub cmdProductos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProductos.Click

        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        intListadoAyuda = 3
        If intListadoAyuda = 1 Or intListadoAyuda = 2 Or intListadoAyuda = 3 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub CambiaIcoImpresion(ByVal Boton As DevComponents.DotNetBar.ButtonItem)
        Boton.Tooltip = "Imprimir"
        Boton.Text = "Imprimir<F7>"
        Boton.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Boton.ItemAlignment = DevComponents.DotNetBar.eItemAlignment.Center
        Boton.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Boton.ImageFixedSize = New System.Drawing.Size(40, 40)
        Boton.Image = ObtieneImagen("multifunction_printer_icon.png")
    End Sub

    Private Sub cmdiSalir_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub

    Private Function ObtieneImagen(ByVal NombreImagen As String) As System.Drawing.Image
        Dim imagen As System.Drawing.Image
        Try
            'Dim file_name As String = Application.
            Dim NombreCarpeta As String
            Dim NombreArchivo As String = String.Empty
            NombreCarpeta = System.IO.Directory.GetCurrentDirectory()
            If NombreCarpeta.EndsWith("\bin\Debug") Then
                NombreCarpeta = NombreCarpeta.Replace("\bin\Debug", "")
            End If
            If NombreCarpeta.EndsWith("\bin") Then
                NombreCarpeta = NombreCarpeta.Replace("\bin", "")
            End If
            NombreCarpeta = NombreCarpeta & "\Imagenes\"
            NombreArchivo = NombreCarpeta & NombreImagen

            'imagen = Image.FromFile(NombreArchivo)
            imagen = System.Drawing.Image.FromFile(NombreArchivo)

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Return Nothing
        End Try
        Return imagen
    End Function

    Private Sub cmdiLimpiar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiLimpiar.Click
        Limpiar()
    End Sub

    Private Sub frmProformas_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.F3 Then
            intTipoFactura = CInt(Label18.Text)
            lngRegAgencia = CInt(Label19.Text)
            If intTipoFactura = 3 Or intTipoFactura = 6 Then
                ''If MSFlexGrid2.Rows <= 1 Then
                ''    MsgBox("No hay productos a anular", MsgBoxStyle.Critical, "Error de Datos")
                ''    Exit Sub
                ''End If
                ''Anular()
                MsgBox("Factura fue Anulada Satisfactoriamente.", MsgBoxStyle.Exclamation, "Anulación de Factura")
                'txtNumeroFactura.Focus()
                ddlSerie.Focus()
            ElseIf intTipoFactura = 2 Or intTipoFactura = 5 Or intTipoFactura = 7 Or intTipoFactura = 8 Or intTipoFactura = 9 Or intTipoFactura = 10 Then
                '                txtSerie.Enabled = True
                ''If MSFlexGrid2.Rows <= 1 Then
                ''    MsgBox("No hay productos a facturar", MsgBoxStyle.Critical, "Error de Datos")
                ''    txtCantidad.Focus()
                ''    Exit Sub
                ''End If
                ''Guardar()
            End If
        ElseIf e.KeyCode = Keys.F4 Then
            Limpiar()
        ElseIf e.KeyCode = Keys.F5 Then
            If MenuItem5.Visible = True Then
                intListadoAyuda = 1
            ElseIf MenuItem6.Visible = True Then
                intListadoAyuda = 2
            ElseIf MenuItem7.Visible = True Then
                intListadoAyuda = 3
            End If
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        ElseIf e.KeyCode = Keys.F7 Then
            ''If MSFlexGrid2.Rows <= 1 Then
            ''    MsgBox("No hay productos a facturar", MsgBoxStyle.Critical, "Error de Datos")
            ''    txtCantidad.Focus()
            ''    Exit Sub
            ''End If
            ''intTipoFactura = CInt(Label18.Text)
            ''lngRegAgencia = CInt(Label19.Text)
            ''Guardar()
        End If
    End Sub

    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        Dim rpt As New actrptViewer

        If dgvDetalle.Rows.Count > 0 Then
            IngresarProforma()

            intRptProformas = 1
            strQuery = "spConsultarProformaXNumeroProforma " & strNumeroProforma
            rpt.MdiParent = Sistemas_Gerenciales.frmPrincipal.ActiveForm
            rpt.Show()
            strNumeroProforma = String.Empty

        Else
            MessageBoxEx.Show("No hay detalle a guardar", "Guardar Proforma", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub dgvDetalle_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDetalle.CellEndEdit
        Dim i As Integer
        Dim TotalAnterior, ImpuestoAnterior As Double

        If dgvDetalle.CurrentCell.ColumnIndex = 0 Then
            dgvDetalle.CurrentRow.Cells("Total").Value = dgvDetalle.CurrentRow.Cells("Cantidad").Value * dgvDetalle.CurrentRow.Cells("Valor").Value
            TotalAnterior = 0
            txtSubTotal.Text = 0
            ImpuestoAnterior = 0
            txtImpVenta.Text = 0
            For i = 0 To dgvDetalle.Rows.Count - 1
                TotalAnterior = ConvierteADouble(txtSubTotal.Text)
                txtSubTotal.Text = Format(Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") + TotalAnterior, "#,##0.#0")
                If intImpuesto = 0 Then
                    txtImpVenta.Text = Format(CDbl(txtImpVenta.Text), "#,##0.#0")
                ElseIf intImpuesto = 1 Then
                    ImpuestoAnterior = ConvierteADouble(txtImpVenta.Text)
                    txtImpVenta.Text = Format(Format((Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + ImpuestoAnterior, "#,##0.#0")
                End If

                txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")

            Next
            Limpiar2()
        ElseIf dgvDetalle.CurrentCell.ColumnIndex = 5 Then
            dgvDetalle.CurrentRow.Cells("Total").Value = dgvDetalle.CurrentRow.Cells("Cantidad").Value * dgvDetalle.CurrentRow.Cells("Valor").Value
            TotalAnterior = 0
            txtSubTotal.Text = 0
            ImpuestoAnterior = 0
            txtImpVenta.Text = 0
            For i = 0 To dgvDetalle.Rows.Count - 1
                TotalAnterior = ConvierteADouble(txtSubTotal.Text)
                txtSubTotal.Text = Format(Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") + TotalAnterior, "#,##0.#0")
                If intImpuesto = 0 Then
                    txtImpVenta.Text = Format(CDbl(txtImpVenta.Text), "#,##0.#0")
                ElseIf intImpuesto = 1 Then
                    ImpuestoAnterior = ConvierteADouble(txtImpVenta.Text)
                    txtImpVenta.Text = Format(Format((Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + ImpuestoAnterior, "#,##0.#0")
                End If

                txtTotal.Text = Format(CDbl(txtSubTotal.Text) + CDbl(txtImpVenta.Text) - CDbl(txtRetencion.Text), "#,##0.#0")

            Next
            Limpiar2()
        End If

    End Sub

    Private Sub dgvDetalle_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgvDetalle.DoubleClick
        EliminarRegistroGrid()
    End Sub

End Class