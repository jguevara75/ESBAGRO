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

Public Class frmPedidoInventario
    Inherits DevComponents.DotNetBar.Office2007Form
    'Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem12 As System.Windows.Forms.MenuItem
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lblTipoPrecio As System.Windows.Forms.Label
    Friend WithEvents DPkFechaFactura As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtNumeroFactura As System.Windows.Forms.TextBox
    Friend WithEvents txtProducto As System.Windows.Forms.TextBox
    Friend WithEvents txtCantidad As System.Windows.Forms.TextBox
    Friend WithEvents ddlTipoPrecio As System.Windows.Forms.ComboBox
    Friend WithEvents txtPrecio As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox10 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox11 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox12 As System.Windows.Forms.TextBox
    Friend WithEvents txtNumeroVendedor As System.Windows.Forms.TextBox
    Friend WithEvents txtNumeroCliente As System.Windows.Forms.TextBox
    Friend WithEvents txtDepartamento As System.Windows.Forms.TextBox
    Friend WithEvents txtNegocio As System.Windows.Forms.TextBox
    Friend WithEvents TextBox17 As System.Windows.Forms.TextBox
    Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem5 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem6 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem7 As System.Windows.Forms.MenuItem
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents MenuItem8 As System.Windows.Forms.MenuItem
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents lblSerie As System.Windows.Forms.Label
    Friend WithEvents ddlSerie As System.Windows.Forms.ComboBox
    Friend WithEvents txtAgenciaOrigen As System.Windows.Forms.TextBox
    Friend WithEvents cbeAgenciaDestino As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents UltraStatusBar1 As Infragistics.Win.UltraWinStatusBar.UltraStatusBar
    Friend WithEvents bHerramientas As DevComponents.DotNetBar.Bar
    Friend WithEvents cmdOK As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents CmdAnular As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem3 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiLimpiar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem5 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdImprimir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiSalir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents cbeAgenciasOrigen As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents dgvDetalle As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Cantidad As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Unidad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Codigo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Producto As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Impuesto As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Valor As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Total As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents IdProducto As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PrecioCosto As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TipoPrecio As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label19 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPedidoInventario))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim UltraStatusPanel1 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel
        Dim UltraStatusPanel2 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.MainMenu1 = New System.Windows.Forms.MainMenu(Me.components)
        Me.MenuItem1 = New System.Windows.Forms.MenuItem
        Me.MenuItem2 = New System.Windows.Forms.MenuItem
        Me.MenuItem3 = New System.Windows.Forms.MenuItem
        Me.MenuItem12 = New System.Windows.Forms.MenuItem
        Me.MenuItem5 = New System.Windows.Forms.MenuItem
        Me.MenuItem6 = New System.Windows.Forms.MenuItem
        Me.MenuItem7 = New System.Windows.Forms.MenuItem
        Me.MenuItem8 = New System.Windows.Forms.MenuItem
        Me.MenuItem4 = New System.Windows.Forms.MenuItem
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cbeAgenciasOrigen = New DevComponents.DotNetBar.Controls.ComboBoxEx
        Me.txtAgenciaOrigen = New System.Windows.Forms.TextBox
        Me.cbeAgenciaDestino = New DevComponents.DotNetBar.Controls.ComboBoxEx
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.ddlSerie = New System.Windows.Forms.ComboBox
        Me.lblSerie = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.TextBox17 = New System.Windows.Forms.TextBox
        Me.txtNegocio = New System.Windows.Forms.TextBox
        Me.txtDepartamento = New System.Windows.Forms.TextBox
        Me.txtNumeroCliente = New System.Windows.Forms.TextBox
        Me.txtNumeroVendedor = New System.Windows.Forms.TextBox
        Me.txtPrecio = New System.Windows.Forms.TextBox
        Me.ddlTipoPrecio = New System.Windows.Forms.ComboBox
        Me.txtCantidad = New System.Windows.Forms.TextBox
        Me.txtProducto = New System.Windows.Forms.TextBox
        Me.txtNumeroFactura = New System.Windows.Forms.TextBox
        Me.DPkFechaFactura = New System.Windows.Forms.DateTimePicker
        Me.lblTipoPrecio = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.dgvDetalle = New DevComponents.DotNetBar.Controls.DataGridViewX
        Me.Cantidad = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.Unidad = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Producto = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Impuesto = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Valor = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.Total = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.IdProducto = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PrecioCosto = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TipoPrecio = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.TextBox12 = New System.Windows.Forms.TextBox
        Me.TextBox11 = New System.Windows.Forms.TextBox
        Me.TextBox10 = New System.Windows.Forms.TextBox
        Me.TextBox9 = New System.Windows.Forms.TextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.UltraStatusBar1 = New Infragistics.Win.UltraWinStatusBar.UltraStatusBar
        Me.bHerramientas = New DevComponents.DotNetBar.Bar
        Me.cmdOK = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem
        Me.CmdAnular = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem3 = New DevComponents.DotNetBar.LabelItem
        Me.cmdiLimpiar = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem5 = New DevComponents.DotNetBar.LabelItem
        Me.cmdImprimir = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem2 = New DevComponents.DotNetBar.LabelItem
        Me.cmdiSalir = New DevComponents.DotNetBar.ButtonItem
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "")
        Me.ImageList1.Images.SetKeyName(1, "")
        Me.ImageList1.Images.SetKeyName(2, "")
        Me.ImageList1.Images.SetKeyName(3, "")
        Me.ImageList1.Images.SetKeyName(4, "")
        Me.ImageList1.Images.SetKeyName(5, "")
        Me.ImageList1.Images.SetKeyName(6, "")
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3, Me.MenuItem12, Me.MenuItem4})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.Text = "&Guardar"
        '
        'MenuItem2
        '
        Me.MenuItem2.Index = 1
        Me.MenuItem2.Text = "&Cancelar"
        '
        'MenuItem3
        '
        Me.MenuItem3.Index = 2
        Me.MenuItem3.Text = "L&impiar"
        '
        'MenuItem12
        '
        Me.MenuItem12.Index = 3
        Me.MenuItem12.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem5, Me.MenuItem6, Me.MenuItem7, Me.MenuItem8})
        Me.MenuItem12.Text = "&Listado"
        '
        'MenuItem5
        '
        Me.MenuItem5.Index = 0
        Me.MenuItem5.Text = "Vendedores"
        '
        'MenuItem6
        '
        Me.MenuItem6.Index = 1
        Me.MenuItem6.Text = "Clientes"
        '
        'MenuItem7
        '
        Me.MenuItem7.Index = 2
        Me.MenuItem7.Text = "Productos"
        '
        'MenuItem8
        '
        Me.MenuItem8.Index = 3
        Me.MenuItem8.Text = "Refrescar"
        '
        'MenuItem4
        '
        Me.MenuItem4.Index = 4
        Me.MenuItem4.Text = "&Salir"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cbeAgenciasOrigen)
        Me.GroupBox1.Controls.Add(Me.txtAgenciaOrigen)
        Me.GroupBox1.Controls.Add(Me.cbeAgenciaDestino)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.ddlSerie)
        Me.GroupBox1.Controls.Add(Me.lblSerie)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.TextBox17)
        Me.GroupBox1.Controls.Add(Me.txtNegocio)
        Me.GroupBox1.Controls.Add(Me.txtDepartamento)
        Me.GroupBox1.Controls.Add(Me.txtNumeroCliente)
        Me.GroupBox1.Controls.Add(Me.txtNumeroVendedor)
        Me.GroupBox1.Controls.Add(Me.txtPrecio)
        Me.GroupBox1.Controls.Add(Me.ddlTipoPrecio)
        Me.GroupBox1.Controls.Add(Me.txtCantidad)
        Me.GroupBox1.Controls.Add(Me.txtProducto)
        Me.GroupBox1.Controls.Add(Me.txtNumeroFactura)
        Me.GroupBox1.Controls.Add(Me.DPkFechaFactura)
        Me.GroupBox1.Controls.Add(Me.lblTipoPrecio)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 69)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 135)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        '
        'cbeAgenciasOrigen
        '
        Me.cbeAgenciasOrigen.DisplayMember = "Text"
        Me.cbeAgenciasOrigen.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbeAgenciasOrigen.FormattingEnabled = True
        Me.cbeAgenciasOrigen.ItemHeight = 14
        Me.cbeAgenciasOrigen.Location = New System.Drawing.Point(100, 45)
        Me.cbeAgenciasOrigen.Name = "cbeAgenciasOrigen"
        Me.cbeAgenciasOrigen.Size = New System.Drawing.Size(236, 20)
        Me.cbeAgenciasOrigen.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2010
        Me.cbeAgenciasOrigen.TabIndex = 39
        Me.cbeAgenciasOrigen.Visible = False
        '
        'txtAgenciaOrigen
        '
        Me.txtAgenciaOrigen.Location = New System.Drawing.Point(100, 46)
        Me.txtAgenciaOrigen.Name = "txtAgenciaOrigen"
        Me.txtAgenciaOrigen.ReadOnly = True
        Me.txtAgenciaOrigen.Size = New System.Drawing.Size(219, 20)
        Me.txtAgenciaOrigen.TabIndex = 38
        '
        'cbeAgenciaDestino
        '
        Me.cbeAgenciaDestino.DisplayMember = "Text"
        Me.cbeAgenciaDestino.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbeAgenciaDestino.FormattingEnabled = True
        Me.cbeAgenciaDestino.ItemHeight = 14
        Me.cbeAgenciaDestino.Location = New System.Drawing.Point(430, 45)
        Me.cbeAgenciaDestino.Name = "cbeAgenciaDestino"
        Me.cbeAgenciaDestino.Size = New System.Drawing.Size(236, 20)
        Me.cbeAgenciaDestino.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cbeAgenciaDestino.TabIndex = 37
        Me.cbeAgenciaDestino.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(344, 48)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 36
        Me.Label5.Text = "A la Agencia"
        Me.Label5.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(7, 49)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 13)
        Me.Label10.TabIndex = 35
        Me.Label10.Text = "De la Agencia"
        '
        'ddlSerie
        '
        Me.ddlSerie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlSerie.Location = New System.Drawing.Point(194, 16)
        Me.ddlSerie.Name = "ddlSerie"
        Me.ddlSerie.Size = New System.Drawing.Size(48, 21)
        Me.ddlSerie.TabIndex = 1
        Me.ddlSerie.Tag = "Serie por agencia"
        '
        'lblSerie
        '
        Me.lblSerie.AutoSize = True
        Me.lblSerie.Location = New System.Drawing.Point(158, 16)
        Me.lblSerie.Name = "lblSerie"
        Me.lblSerie.Size = New System.Drawing.Size(36, 13)
        Me.lblSerie.TabIndex = 27
        Me.lblSerie.Text = "Serie"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(26, 109)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(43, 13)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Precio"
        '
        'TextBox17
        '
        Me.TextBox17.Location = New System.Drawing.Point(691, 16)
        Me.TextBox17.Name = "TextBox17"
        Me.TextBox17.Size = New System.Drawing.Size(24, 20)
        Me.TextBox17.TabIndex = 25
        Me.TextBox17.TabStop = False
        Me.TextBox17.Text = "0"
        Me.TextBox17.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox17.Visible = False
        '
        'txtNegocio
        '
        Me.txtNegocio.Location = New System.Drawing.Point(723, 88)
        Me.txtNegocio.Name = "txtNegocio"
        Me.txtNegocio.Size = New System.Drawing.Size(40, 20)
        Me.txtNegocio.TabIndex = 24
        Me.txtNegocio.TabStop = False
        Me.txtNegocio.Tag = ""
        Me.txtNegocio.Text = "Negocio"
        Me.txtNegocio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNegocio.Visible = False
        '
        'txtDepartamento
        '
        Me.txtDepartamento.Location = New System.Drawing.Point(723, 64)
        Me.txtDepartamento.Name = "txtDepartamento"
        Me.txtDepartamento.Size = New System.Drawing.Size(40, 20)
        Me.txtDepartamento.TabIndex = 23
        Me.txtDepartamento.TabStop = False
        Me.txtDepartamento.Tag = ""
        Me.txtDepartamento.Text = "Departamento"
        Me.txtDepartamento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDepartamento.Visible = False
        '
        'txtNumeroCliente
        '
        Me.txtNumeroCliente.Location = New System.Drawing.Point(723, 40)
        Me.txtNumeroCliente.Name = "txtNumeroCliente"
        Me.txtNumeroCliente.Size = New System.Drawing.Size(40, 20)
        Me.txtNumeroCliente.TabIndex = 22
        Me.txtNumeroCliente.TabStop = False
        Me.txtNumeroCliente.Tag = ""
        Me.txtNumeroCliente.Text = "Cliente"
        Me.txtNumeroCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNumeroCliente.Visible = False
        '
        'txtNumeroVendedor
        '
        Me.txtNumeroVendedor.Location = New System.Drawing.Point(723, 16)
        Me.txtNumeroVendedor.Name = "txtNumeroVendedor"
        Me.txtNumeroVendedor.Size = New System.Drawing.Size(40, 20)
        Me.txtNumeroVendedor.TabIndex = 21
        Me.txtNumeroVendedor.TabStop = False
        Me.txtNumeroVendedor.Tag = ""
        Me.txtNumeroVendedor.Text = "Vendedor"
        Me.txtNumeroVendedor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNumeroVendedor.Visible = False
        '
        'txtPrecio
        '
        Me.txtPrecio.Location = New System.Drawing.Point(72, 109)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.ReadOnly = True
        Me.txtPrecio.Size = New System.Drawing.Size(87, 20)
        Me.txtPrecio.TabIndex = 12
        Me.txtPrecio.Tag = "Valor del Precio"
        Me.txtPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ddlTipoPrecio
        '
        Me.ddlTipoPrecio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlTipoPrecio.Location = New System.Drawing.Point(373, 81)
        Me.ddlTipoPrecio.Name = "ddlTipoPrecio"
        Me.ddlTipoPrecio.Size = New System.Drawing.Size(193, 21)
        Me.ddlTipoPrecio.TabIndex = 11
        Me.ddlTipoPrecio.Tag = "Tipo de Precio"
        '
        'txtCantidad
        '
        Me.txtCantidad.Location = New System.Drawing.Point(72, 80)
        Me.txtCantidad.Name = "txtCantidad"
        Me.txtCantidad.Size = New System.Drawing.Size(63, 20)
        Me.txtCantidad.TabIndex = 8
        Me.txtCantidad.Tag = "Cantidad a Requisar"
        Me.txtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtProducto
        '
        Me.txtProducto.Location = New System.Drawing.Point(201, 80)
        Me.txtProducto.Name = "txtProducto"
        Me.txtProducto.Size = New System.Drawing.Size(91, 20)
        Me.txtProducto.TabIndex = 9
        Me.txtProducto.Tag = "Código del Producto"
        '
        'txtNumeroFactura
        '
        Me.txtNumeroFactura.Location = New System.Drawing.Point(293, 16)
        Me.txtNumeroFactura.Name = "txtNumeroFactura"
        Me.txtNumeroFactura.ReadOnly = True
        Me.txtNumeroFactura.Size = New System.Drawing.Size(72, 20)
        Me.txtNumeroFactura.TabIndex = 2
        Me.txtNumeroFactura.Tag = "Número de Requisa"
        '
        'DPkFechaFactura
        '
        Me.DPkFechaFactura.CustomFormat = "dd-MMM-yyyy"
        Me.DPkFechaFactura.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DPkFechaFactura.Location = New System.Drawing.Point(48, 16)
        Me.DPkFechaFactura.Name = "DPkFechaFactura"
        Me.DPkFechaFactura.Size = New System.Drawing.Size(104, 20)
        Me.DPkFechaFactura.TabIndex = 0
        Me.DPkFechaFactura.Tag = "Fecha de Ingreso"
        '
        'lblTipoPrecio
        '
        Me.lblTipoPrecio.AutoSize = True
        Me.lblTipoPrecio.Location = New System.Drawing.Point(301, 81)
        Me.lblTipoPrecio.Name = "lblTipoPrecio"
        Me.lblTipoPrecio.Size = New System.Drawing.Size(72, 13)
        Me.lblTipoPrecio.TabIndex = 9
        Me.lblTipoPrecio.Text = "Tipo Precio"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 80)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(57, 13)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Cantidad"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(145, 80)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 13)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Producto"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(245, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Número"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvDetalle)
        Me.GroupBox2.Controls.Add(Me.Label19)
        Me.GroupBox2.Controls.Add(Me.Label18)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.TextBox12)
        Me.GroupBox2.Controls.Add(Me.TextBox11)
        Me.GroupBox2.Controls.Add(Me.TextBox10)
        Me.GroupBox2.Controls.Add(Me.TextBox9)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Location = New System.Drawing.Point(0, 210)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(778, 225)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        '
        'dgvDetalle
        '
        Me.dgvDetalle.AllowUserToAddRows = False
        Me.dgvDetalle.AllowUserToDeleteRows = False
        Me.dgvDetalle.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDetalle.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDetalle.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Cantidad, Me.Unidad, Me.Codigo, Me.Producto, Me.Impuesto, Me.Valor, Me.Total, Me.IdProducto, Me.PrecioCosto, Me.TipoPrecio})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetalle.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDetalle.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.dgvDetalle.Location = New System.Drawing.Point(6, 13)
        Me.dgvDetalle.Name = "dgvDetalle"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDetalle.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetalle.Size = New System.Drawing.Size(765, 149)
        Me.dgvDetalle.TabIndex = 94
        '
        'Cantidad
        '
        '
        '
        '
        Me.Cantidad.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Cantidad.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Cantidad.HeaderText = "Cantidad"
        Me.Cantidad.Increment = 1
        Me.Cantidad.Name = "Cantidad"
        Me.Cantidad.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Cantidad.Width = 70
        '
        'Unidad
        '
        Me.Unidad.HeaderText = "Unidad"
        Me.Unidad.Name = "Unidad"
        Me.Unidad.ReadOnly = True
        Me.Unidad.Width = 60
        '
        'Codigo
        '
        Me.Codigo.HeaderText = "Codigo"
        Me.Codigo.Name = "Codigo"
        Me.Codigo.ReadOnly = True
        Me.Codigo.Width = 80
        '
        'Producto
        '
        Me.Producto.HeaderText = "Producto"
        Me.Producto.Name = "Producto"
        Me.Producto.ReadOnly = True
        Me.Producto.Width = 280
        '
        'Impuesto
        '
        Me.Impuesto.HeaderText = "Impuesto"
        Me.Impuesto.Name = "Impuesto"
        Me.Impuesto.ReadOnly = True
        Me.Impuesto.Width = 65
        '
        'Valor
        '
        '
        '
        '
        Me.Valor.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Valor.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Valor.HeaderText = "Valor"
        Me.Valor.Increment = 1
        Me.Valor.Name = "Valor"
        Me.Valor.Width = 90
        '
        'Total
        '
        '
        '
        '
        Me.Total.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Total.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Total.HeaderText = "Total"
        Me.Total.Increment = 1
        Me.Total.Name = "Total"
        Me.Total.ReadOnly = True
        '
        'IdProducto
        '
        Me.IdProducto.HeaderText = "IdProducto"
        Me.IdProducto.Name = "IdProducto"
        Me.IdProducto.ReadOnly = True
        Me.IdProducto.Visible = False
        '
        'PrecioCosto
        '
        Me.PrecioCosto.HeaderText = "PrecioCosto"
        Me.PrecioCosto.Name = "PrecioCosto"
        Me.PrecioCosto.ReadOnly = True
        Me.PrecioCosto.Visible = False
        '
        'TipoPrecio
        '
        Me.TipoPrecio.HeaderText = "Tipo Precio"
        Me.TipoPrecio.Name = "TipoPrecio"
        Me.TipoPrecio.ReadOnly = True
        Me.TipoPrecio.Visible = False
        '
        'Label19
        '
        Me.Label19.Location = New System.Drawing.Point(64, 176)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(56, 16)
        Me.Label19.TabIndex = 65
        Me.Label19.Text = "Label19"
        Me.Label19.Visible = False
        '
        'Label18
        '
        Me.Label18.Location = New System.Drawing.Point(8, 176)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(56, 16)
        Me.Label18.TabIndex = 64
        Me.Label18.Text = "Label18"
        Me.Label18.Visible = False
        '
        'Label17
        '
        Me.Label17.Location = New System.Drawing.Point(451, 223)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(64, 16)
        Me.Label17.TabIndex = 63
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(296, 195)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(93, 20)
        Me.Label16.TabIndex = 62
        Me.Label16.Text = "ANULADA"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(304, 171)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(81, 13)
        Me.Label15.TabIndex = 61
        Me.Label15.Text = "<F5> AYUDA"
        '
        'TextBox12
        '
        Me.TextBox12.Location = New System.Drawing.Point(673, 191)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(96, 20)
        Me.TextBox12.TabIndex = 60
        Me.TextBox12.TabStop = False
        Me.TextBox12.Tag = "Cantidad a Requisar"
        Me.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox11
        '
        Me.TextBox11.Location = New System.Drawing.Point(503, 191)
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(96, 20)
        Me.TextBox11.TabIndex = 59
        Me.TextBox11.TabStop = False
        Me.TextBox11.Tag = "Cantidad a Requisar"
        Me.TextBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox11.Visible = False
        '
        'TextBox10
        '
        Me.TextBox10.Location = New System.Drawing.Point(503, 167)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New System.Drawing.Size(96, 20)
        Me.TextBox10.TabIndex = 58
        Me.TextBox10.TabStop = False
        Me.TextBox10.Tag = "Cantidad a Requisar"
        Me.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox10.Visible = False
        '
        'TextBox9
        '
        Me.TextBox9.Location = New System.Drawing.Point(673, 165)
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New System.Drawing.Size(96, 20)
        Me.TextBox9.TabIndex = 57
        Me.TextBox9.TabStop = False
        Me.TextBox9.Tag = "Cantidad a Requisar"
        Me.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(609, 191)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(34, 13)
        Me.Label14.TabIndex = 56
        Me.Label14.Text = "Total "
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(439, 191)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(56, 13)
        Me.Label13.TabIndex = 55
        Me.Label13.Text = "Retención"
        Me.Label13.Visible = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(439, 167)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(55, 13)
        Me.Label12.TabIndex = 54
        Me.Label12.Text = "Imp Venta"
        Me.Label12.Visible = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(609, 165)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(53, 13)
        Me.Label11.TabIndex = 53
        Me.Label11.Text = "Sub Total"
        '
        'Timer1
        '
        '
        'UltraStatusBar1
        '
        Me.UltraStatusBar1.Location = New System.Drawing.Point(0, 424)
        Me.UltraStatusBar1.Name = "UltraStatusBar1"
        UltraStatusPanel2.Width = 400
        Me.UltraStatusBar1.Panels.AddRange(New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel() {UltraStatusPanel1, UltraStatusPanel2})
        Me.UltraStatusBar1.Size = New System.Drawing.Size(789, 23)
        Me.UltraStatusBar1.TabIndex = 20
        Me.UltraStatusBar1.Text = "UltraStatusBar1"
        Me.UltraStatusBar1.ViewStyle = Infragistics.Win.UltraWinStatusBar.ViewStyle.Office2007
        '
        'bHerramientas
        '
        Me.bHerramientas.AntiAlias = True
        Me.bHerramientas.Dock = System.Windows.Forms.DockStyle.Top
        Me.bHerramientas.DockedBorderStyle = DevComponents.DotNetBar.eBorderType.DoubleLine
        Me.bHerramientas.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.cmdOK, Me.LabelItem1, Me.CmdAnular, Me.LabelItem3, Me.cmdiLimpiar, Me.LabelItem5, Me.cmdImprimir, Me.LabelItem2, Me.cmdiSalir})
        Me.bHerramientas.Location = New System.Drawing.Point(0, 0)
        Me.bHerramientas.MinimumSize = New System.Drawing.Size(0, 50)
        Me.bHerramientas.Name = "bHerramientas"
        Me.bHerramientas.Size = New System.Drawing.Size(789, 71)
        Me.bHerramientas.Stretch = True
        Me.bHerramientas.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.bHerramientas.TabIndex = 35
        Me.bHerramientas.TabStop = False
        Me.bHerramientas.Text = "Exportar"
        '
        'cmdOK
        '
        Me.cmdOK.Image = CType(resources.GetObject("cmdOK.Image"), System.Drawing.Image)
        Me.cmdOK.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.cmdOK.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.cmdOK.ItemAlignment = DevComponents.DotNetBar.eItemAlignment.Center
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Text = "Guardar<F3>"
        Me.cmdOK.Tooltip = "Aplicar Cambios"
        Me.cmdOK.Visible = False
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Text = "  "
        '
        'CmdAnular
        '
        Me.CmdAnular.Image = CType(resources.GetObject("CmdAnular.Image"), System.Drawing.Image)
        Me.CmdAnular.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.CmdAnular.ImageListSizeSelection = DevComponents.DotNetBar.eButtonImageListSelection.Large
        Me.CmdAnular.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.CmdAnular.Name = "CmdAnular"
        Me.CmdAnular.Text = "Anular<F3>"
        Me.CmdAnular.Tooltip = "Anular Requisa"
        Me.CmdAnular.Visible = False
        '
        'LabelItem3
        '
        Me.LabelItem3.Name = "LabelItem3"
        Me.LabelItem3.Text = "  "
        '
        'cmdiLimpiar
        '
        Me.cmdiLimpiar.Image = CType(resources.GetObject("cmdiLimpiar.Image"), System.Drawing.Image)
        Me.cmdiLimpiar.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.cmdiLimpiar.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.cmdiLimpiar.Name = "cmdiLimpiar"
        Me.cmdiLimpiar.Text = "Limpar<F4>"
        Me.cmdiLimpiar.Tooltip = "Limpiar"
        '
        'LabelItem5
        '
        Me.LabelItem5.Name = "LabelItem5"
        Me.LabelItem5.Text = "  "
        '
        'cmdImprimir
        '
        Me.cmdImprimir.Image = CType(resources.GetObject("cmdImprimir.Image"), System.Drawing.Image)
        Me.cmdImprimir.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.cmdImprimir.ImageListSizeSelection = DevComponents.DotNetBar.eButtonImageListSelection.Large
        Me.cmdImprimir.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.cmdImprimir.Name = "cmdImprimir"
        Me.cmdImprimir.Text = "Imprimir<F7>"
        Me.cmdImprimir.Tooltip = "Imprimir requisa"
        Me.cmdImprimir.Visible = False
        '
        'LabelItem2
        '
        Me.LabelItem2.Name = "LabelItem2"
        Me.LabelItem2.Text = "  "
        '
        'cmdiSalir
        '
        Me.cmdiSalir.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.cmdiSalir.Image = CType(resources.GetObject("cmdiSalir.Image"), System.Drawing.Image)
        Me.cmdiSalir.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.cmdiSalir.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.cmdiSalir.ItemAlignment = DevComponents.DotNetBar.eItemAlignment.Center
        Me.cmdiSalir.Name = "cmdiSalir"
        Me.cmdiSalir.Text = "Salir<ESC>"
        Me.cmdiSalir.Tooltip = "Salir"
        '
        'frmPedidoInventario
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(789, 447)
        Me.Controls.Add(Me.bHerramientas)
        Me.Controls.Add(Me.UltraStatusBar1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmPedidoInventario"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pedidos de Inventario"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.dgvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim sSerie As String = String.Empty
    Dim lCodigoAgenciaxDefecto As Integer = 0
    Dim lAgenciaCasaMatriz As Integer = 0
    Dim lIndicaCasaMatriz As Integer = 0
    Dim inExisteFactura As Integer = 0
    Dim strUnidad As String
    Dim strFacturas As String
    Dim strDescrip As String
    Dim strNombreSucursal As String
    Dim intImpuesto As Integer
    Dim intImprimir As Integer
    Dim intRow, intCol As Integer
    Dim lngRegistro2 As Long
    Dim IndicaImprimir As Integer = 0
    Public txtCollection As New Collection
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmPedidoInventario"

    Private Sub frmPedidoInventario_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        intDiaFact = 0
        strMesFact = ""
        lngYearFact = 0
        strVendedor = ""
        strNumeroFact = ""
        strCodCliFact = ""
        strClienteFact = ""

        Select Case intTipoFactura
            Case ENPedidoInventario.INGRESAR_PEDIDOS, _
                ENPedidoInventario.MODIFICAR_PEDIDOS
                cmdOK.Visible = True
                CmdAnular.Visible = False
                cmdImprimir.Visible = False
            Case ENPedidoInventario.CONSULTAR_PEDIDOS
                cmdOK.Visible = False
                CmdAnular.Visible = False
                cmdImprimir.Visible = True
                'dgvDetalle.Enabled = False
                dgvDetalle.Columns("Cantidad").ReadOnly = True
                dgvDetalle.Columns("Valor").ReadOnly = True
                'Case ENTipoTraslado.TRASLADO_ANULAR
                '    cmdOK.Visible = False
                '    CmdAnular.Visible = True
                '    cmdImprimir.Visible = False
                '    'dgvDetalle.Enabled = False
                '    dgvDetalle.Columns("Cantidad").ReadOnly = True
                '    dgvDetalle.Columns("Valor").ReadOnly = True
        End Select

        strUnidad = ""
        strDescrip = ""
        lngRegistro = 0
        intImprimir = 0
        txtCollection.Add(txtNumeroFactura)
        'txtCollection.Add(txtDias)
        'txtCollection.Add(txtVence)
        'txtCollection.Add(txtNombreVendedor)
        'txtCollection.Add(txtNombreCliente)
        txtCollection.Add(txtProducto)
        txtCollection.Add(txtCantidad)
        txtCollection.Add(txtPrecio)
        txtCollection.Add(TextBox9)
        txtCollection.Add(TextBox10)
        txtCollection.Add(TextBox11)
        txtCollection.Add(TextBox12)
        txtCollection.Add(txtNumeroVendedor)
        txtCollection.Add(txtNumeroCliente)
        txtCollection.Add(txtDepartamento)
        txtCollection.Add(txtNegocio)
        CargaTipoPrecio()
        ObtieneAgenciaCasaMatriz()
        ObtieneAgenciaxDefecto()
        lngRegAgencia = lCodigoAgenciaxDefecto
        cbeAgenciaDestino.DataSource = ObtieneAgenciaUsuario()
        cbeAgenciaDestino.DisplayMember = "Descripcion"
        cbeAgenciaDestino.ValueMember = "codigo"

        'If lCodigoAgenciaxDefecto = lAgenciaCasaMatriz Then
        '    cbeAgenciaDestino.Enabled = True
        'Else
        '    cbeAgenciaDestino.Enabled = False
        '    cbeAgenciaDestino.SelectedValue = lAgenciaCasaMatriz
        'End If

        'UbicarAgencia(lngRegUsuario)
        'If (lngRegAgencia = 0) Then
        '    lngRegAgencia = 0
        '    frmNew.ShowDialog()
        '    If lngRegAgencia = 0 Then
        '        MsgBox("No escogio una agencia en que trabajar.", MsgBoxStyle.Critical)
        '    End If
        'End If
        Limpiar()
        MenuItem8.Visible = False
        'If intTipoFactura = 3 Or intTipoFactura = 2 Then
        '    ddlSerie.Focus()
        'End If

        'If intTipoFactura = 2 Or intTipoFactura = 5 Then
        '    ddlSerie.Visible = False
        '    lblSerie.Visible = False
        '    MenuItem8.Visible = True
        '    UbicarPendientes()
        'End If

        'If lngRegAgencia = 0 Then
        '    Timer1.Interval = 200
        '    Timer1.Enabled = True
        'End If
        Label16.Visible = False
        Label18.Text = intTipoFactura
        Label19.Text = lngRegAgencia
        ObtieneSeriexAgencia()
        'ObtieneVendedorPorDefecto()
        ObtengoDatosListadoAyuda()
    End Sub

    Private Sub ObtieneAgenciaxDefecto()
        Try
            strQuery = ""
            strQuery = "select top 1 a.registro,a.codigo,a.Descripcion,CasaMatriz from prm_agencias a where defecto=0"
            If cnnAgro2K.State = ConnectionState.Open Then
                cnnAgro2K.Close()
            End If
            'If cmdAgro2K.Connection.State = ConnectionState.Open Then
            '    cmdAgro2K.Connection.Close()
            'End If
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                lCodigoAgenciaxDefecto = ConvierteAInt(dtrAgro2K.GetValue(0))
                txtAgenciaOrigen.Text = dtrAgro2K.GetValue(2).ToString
                lIndicaCasaMatriz = ConvierteAInt(dtrAgro2K.GetValue(3).ToString)
            End While
        Catch ex As Exception
            MsgBox("Error Al obtener agencias " & ex.Message.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub ObtieneAgenciaCasaMatriz()
        Try
            strQuery = ""
            strQuery = "select top 1 a.registro,a.codigo,a.Descripcion,CasaMatriz from prm_agencias a where CasaMatriz=1"
            If cnnAgro2K.State = ConnectionState.Open Then
                cnnAgro2K.Close()
            End If
            'If cmdAgro2K.Connection.State = ConnectionState.Open Then
            '    cmdAgro2K.Connection.Close()
            'End If
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                lAgenciaCasaMatriz = ConvierteAInt(dtrAgro2K.GetValue(0))
                txtAgenciaOrigen.Text = dtrAgro2K.GetValue(2).ToString
            End While
        Catch ex As Exception
            MsgBox("Error Al obtener agencias " & ex.Message.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Function ObtieneAgenciaUsuario() As DataTable

        Dim table As New DataTable("Agencias")
        table.Columns.Add("Codigo")
        table.Columns.Add("Descripcion")

        Try
            strQuery = ""
            'strQuery = "select a.registro,a.codigo,a.Descripcion from prm_UsuariosAgencias u,prm_agencias a  Where(u.agenregistro = a.registro)  and u.usrregistro = " & lngRegUsuario & " and a.codigo <> " & lCodigoAgenciaxDefecto
            strQuery = "select a.registro,a.codigo,a.Descripcion from prm_agencias a  Where  a.registro <> " & lCodigoAgenciaxDefecto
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
                table.Rows.Add(New Object() {dtrAgro2K.GetValue(0), dtrAgro2K.GetValue(2)})
            End While

        Catch ex As Exception
            MsgBox("Error Al obtener agencias" & ex.Message.ToString(), MsgBoxStyle.Critical)
        End Try
        Return table

    End Function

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
        strQuery = "spObtieneSeriePedidos " & lngRegAgencia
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

    Private Sub frmPedidoInventario_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.F3 Then
            intTipoFactura = CInt(Label18.Text)
            lngRegAgencia = CInt(Label19.Text)
            If intTipoFactura = 4 Then
                'If MSFlexGrid2.Rows <= 1 Then
                If dgvDetalle.Rows.Count <= 0 Then
                    MsgBox("No hay productos a anular", MsgBoxStyle.Critical, "Error de Datos")
                    Exit Sub
                End If
                Anular()
                MsgBox("Pedido fue Anulado Satisfactoriamente.", MsgBoxStyle.Exclamation, "Anulación de Pedidos")
                'txtNumeroFactura.Focus()
                ddlSerie.Focus()
            ElseIf intTipoFactura = 1 Then
                '                txtSerie.Enabled = True
                'If MSFlexGrid2.Rows <= 1 Then
                If dgvDetalle.Rows.Count <= 0 Then
                    MsgBox("No hay productos a Pedir", MsgBoxStyle.Critical, "Error de Datos")
                    txtCantidad.Focus()
                    Exit Sub
                End If
                Guardar()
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
            'If MSFlexGrid2.Rows <= 1 Then
            If dgvDetalle.Rows.Count <= 0 Then
                MsgBox("No hay productos a Pedir", MsgBoxStyle.Critical, "Error de Datos")
                txtCantidad.Focus()
                Exit Sub
            End If
            intTipoFactura = CInt(Label18.Text)
            lngRegAgencia = CInt(Label19.Text)
            Guardar()
        End If

    End Sub

    Private Sub CargaTipoPrecio()
        ddlTipoPrecio.Items.Add(New ListItem("Precio venta publico", 0))
        ddlTipoPrecio.Items.Add(New ListItem("Precio venta distribuidor", 1))
        ddlTipoPrecio.Items.Add(New ListItem("Precio costo", 2))
        ddlTipoPrecio.SelectedIndex = 2
    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click, MenuItem2.Click, MenuItem3.Click, MenuItem4.Click, MenuItem5.Click, MenuItem6.Click, MenuItem7.Click, MenuItem12.Click

        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        Select Case sender.text.ToString
            Case "Imprimir"
                'If MSFlexGrid2.Rows <= 1 Then
                If dgvDetalle.Rows.Count <= 0 Then
                    MsgBox("No hay productos a imprimir", MsgBoxStyle.Critical, "Error de Datos")
                    txtCantidad.Focus()
                    Exit Sub
                End If
                'Guardar()
                'UbicarPendientes()
            Case "&Guardar"
                'If MSFlexGrid2.Rows <= 1 Then
                If dgvDetalle.Rows.Count <= 0 Then
                    MsgBox("No hay productos a Requisar", MsgBoxStyle.Critical, "Error de Datos")
                    Exit Sub
                End If
                'Guardar()
            Case "Anular"
                'If MSFlexGrid2.Rows <= 1 Then
                If dgvDetalle.Rows.Count <= 0 Then
                    MsgBox("No hay productos a anular", MsgBoxStyle.Critical, "Error de Datos")
                    Exit Sub
                End If
                If intTipoFactura = 3 Or intTipoFactura = 6 Then
                    intResp = MsgBox("¿Está Seguro de Anular esta Requisa?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Confirmación de Acción")
                    If intResp = 6 Then
                        Anular()
                        MsgBox("Requisa fue Anulada Satisfactoriamente.", MsgBoxStyle.Exclamation, "Anulación de Requisa")
                        'txtNumeroFactura.Focus()
                        ddlSerie.Focus()
                    End If
                End If
            Case "&Cancelar", "L&impiar" : Limpiar()
            Case "Vendedores" : intListadoAyuda = 1
            Case "Clientes" : intListadoAyuda = 2
            Case "Productos" : intListadoAyuda = 3
            Case "&Salir" : Me.Close()
        End Select
        If intListadoAyuda = 1 Or intListadoAyuda = 2 Or intListadoAyuda = 3 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)

        'intTipoFactura = CInt(Label18.Text)
        'lngRegAgencia = CInt(Label19.Text)
        'Select Case ToolBar1.Buttons.IndexOf(e.Button)
        '    Case 0
        '        If intTipoFactura = 3 Or intTipoFactura = 6 Then
        '            If MSFlexGrid2.Rows <= 1 Then
        '                MsgBox("No hay productos a anular", MsgBoxStyle.Critical, "Error de Datos")
        '                Exit Sub
        '            End If
        '            intResp = MsgBox("¿Está Seguro de Anular esta Requisa?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Confirmación de Anulación")
        '            If intResp = 6 Then
        '                Anular()
        '                MsgBox("Requisa ha sido Anulada Satisfactoriamente.", MsgBoxStyle.Exclamation, "Anulación de Requisa")
        '                'txtNumeroFactura.Focus()
        '                ddlSerie.Focus()
        '            End If
        '        Else
        '            If MSFlexGrid2.Rows <= 1 Then
        '                MsgBox("No hay productos a Requisar", MsgBoxStyle.Critical, "Error de Datos")
        '                txtCantidad.Focus()
        '                Exit Sub
        '            End If
        '            Guardar()
        '        End If
        '    Case 1, 2
        '        Limpiar()
        '    Case 3
        '        Me.Close()
        'End Select

    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumeroFactura.GotFocus, txtProducto.GotFocus, txtCantidad.GotFocus, txtPrecio.GotFocus, ddlTipoPrecio.GotFocus, DPkFechaFactura.GotFocus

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
                If intTipoFactura = 2 Or intTipoFactura = 5 Then
                    MenuItem12.Visible = True
                End If
            Case "txtDia" : strCampo = "Días Crédito"
            Case "txtVencimiento" : strCampo = "Vencimiento"
            Case "txtVendedor" : strCampo = "Vendedor" : MenuItem12.Visible = True : MenuItem5.Visible = True : Label15.Visible = True
            Case "txtCliente" : strCampo = "Cliente"
                If intTipoFactura = 4 Or intTipoFactura = 8 Then
                    MenuItem12.Visible = True
                    MenuItem6.Visible = True
                    Label15.Visible = True
                End If
            Case "txtProducto" : strCampo = "Producto" : MenuItem12.Visible = True : MenuItem7.Visible = True : Label15.Visible = True
            Case "txtCantidad" : strCampo = "Cantidad"
            Case "TextBox8" : strCampo = "Tipo de Precio"
            Case "ddlRentencion" : strCampo = "Retención"
            Case "ddlTipoPrecio" : strCampo = "Tipo Precio"
        End Select
        UltraStatusBar1.Panels.Item(0).Text = strCampo
        UltraStatusBar1.Panels.Item(1).Text = sender.tag
        If sender.name <> "DPkFechaFactura" Then
            sender.selectall()
        End If
        If blnUbicar Then
            ObtengoDatosListadoAyuda()
        End If
    End Sub

    Sub ExtraerFactura()

        Me.Cursor = Cursors.WaitCursor
        Dim lngFecha As Long
        Dim dteFechaIng As Date

        strNumeroUbicarFactura = ""
        strFacturas = ""
        If intTipoFactura <> 2 And intTipoFactura <> 5 Then
            If IsNumeric(txtNumeroFactura.Text) = False Then
                MsgBox("Tiene que ingresar un número de Pedido a extraer.", MsgBoxStyle.Critical, "Error en Digitalización")
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
            If Trim(txtNumeroFactura.Text) = "" Then
                MsgBox("Tiene que ingresar un número de Pedido a extraer.", MsgBoxStyle.Critical, "Error en Digitalización")
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
        Else
            If Trim(txtNumeroFactura.Text) = "" Then
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
        End If

        strNumeroFact = txtNumeroFactura.Text
        If IsNumeric((Microsoft.VisualBasic.Left(strNumeroFact, 1))) = False Then
            strNumeroFact = Mid(strNumeroFact, 2, Len(strNumeroFact))
            If IsNumeric((Microsoft.VisualBasic.Right(strNumeroFact, 1))) = False Then
                strNumeroFact = Mid(strNumeroFact, 1, Len(strNumeroFact) - 1)
            End If
        Else
            If IsNumeric((Microsoft.VisualBasic.Right(strNumeroFact, 1))) = False Then
                strNumeroFact = Mid(strNumeroFact, 1, Len(strNumeroFact) - 1)
            End If
        End If
        If intFechaCambioFactura = 0 Then
            strNumeroFact = ddlSerie.SelectedItem & Format(CLng(strNumeroFact), "0000000") & "C"
        Else
            strNumeroFact = ddlSerie.SelectedItem & Format(CLng(strNumeroFact), "0000000") & "A"
        End If

        If intTipoFactura = 3 Or intTipoFactura = 2 Or intTipoFactura = 9 Then
            '            txtSerie.Enabled = True
            'txtNumeroFactura.Text = ddlSerie.SelectedItem & Format(CLng(txtNumeroFactura.Text), "0000000")
            txtNumeroFactura.Text = Format(CLng(txtNumeroFactura.Text), "0000000")

        End If
        If IsNumeric((Microsoft.VisualBasic.Right(txtNumeroFactura.Text, 1))) = False Then
            strNumeroFact = txtNumeroFactura.Text
        Else
            strNumeroFact = ddlSerie.SelectedItem & txtNumeroFactura.Text.Trim()
        End If

        dtrAgro2K = RNInventario.ExtraerPedidoXNumeroPedido(strNumeroFact)
        If intTipoFactura <> 7 And intTipoFactura <> 8 Then
            Limpiar()
        End If
        lngFecha = 0
        If intTipoFactura = 2 Or intTipoFactura = 3 Or intTipoFactura = 9 Then
            If dtrAgro2K.IsClosed Then
                dtrAgro2K = RNInventario.ExtraerPedidoXNumeroPedido(strNumeroFact)
            End If
            While dtrAgro2K.Read
                TextBox17.Text = 0
                lngFecha = dtrAgro2K.Item("NumFechaIng")
                DPkFechaFactura.Value = DefinirFecha(lngFecha)
                DPkFechaFactura.Value = Format(DPkFechaFactura.Value, "dd-MMM-yyyy")
                txtNumeroFactura.Text = dtrAgro2K.Item("NumeroDocumento")

                dgvDetalle.Rows.Add(Format(dtrAgro2K.Item("Cantidad"), "#,##0.#0"), dtrAgro2K.Item("CadigoUnidad"), dtrAgro2K.Item("CadigoProducto"), _
                                    dtrAgro2K.Item("Descripcion"), IIf(dtrAgro2K.Item("IGV") > 0, "Si", "No"), Format(dtrAgro2K.Item("CostoUnitario"), "#,##0.#0"), _
                                    Format(dtrAgro2K.Item("Total"), "#,##0.#0"), dtrAgro2K.Item("ProdRegistro"))

                TextBox9.Text = Format(dtrAgro2K.Item("SubTotal"), "#,##0.#0")
                TextBox10.Text = Format(dtrAgro2K.Item("Impuesto"), "#,##0.#0")
                TextBox11.Text = Format(dtrAgro2K.Item("Retencion"), "#,##0.#0")
                TextBox12.Text = Format(dtrAgro2K.Item("Total"), "#,##0.#0")
                dblTipoCambio = Format(ConvierteADouble(dtrAgro2K.Item("TipoCambio")), "###0.#0")
                If dtrAgro2K.Item("IdEstado") = 1 Then
                    Label16.Visible = True
                Else
                    Label16.Visible = False
                End If
            End While
        ElseIf intTipoFactura = 5 Or intTipoFactura = 6 Or intTipoFactura = 10 Then
            If dtrAgro2K.IsClosed Then
                dtrAgro2K = RNProduto.ExtraerInventarioTraslado(lngRegAgencia, strNumeroFact, intTipoFactura)
            End If
            While dtrAgro2K.Read
                TextBox17.Text = 0
                lngFecha = dtrAgro2K.Item("NumFechaIng")
                DPkFechaFactura.Value = DefinirFecha(lngFecha)
                DPkFechaFactura.Value = Format(DPkFechaFactura.Value, "dd-MMM-yyyy")
                txtNumeroFactura.Text = dtrAgro2K.Item("NumeroDocumento")
                dblTipoCambio = Format(ConvierteADouble(dtrAgro2K.Item("TipoCambio")), "###0.#0")

                Dim a, b As Double
                If Microsoft.VisualBasic.Right(txtNumeroFactura.Text, 1) = "A" Then
                    a = Format(ConvierteADouble(dtrAgro2K.Item("SubTotal")) / dblTipoCambio, "#,##0.#0")
                Else
                    a = Format(dtrAgro2K.Item("SubTotal"), "#,##0.#0")
                End If
                If Microsoft.VisualBasic.Right(txtNumeroFactura.Text, 1) = "A" Then
                    b = Format(ConvierteADouble(dtrAgro2K.Item("Total")) / dblTipoCambio, "#,##0.#0")
                Else
                    b = Format(dtrAgro2K.Item("Total"), "#,##0.#0")
                End If

                dgvDetalle.Rows.Add(Format(dtrAgro2K.Item("Cantidad"), "#,##0.#0"), dtrAgro2K.Item("CadigoUnidad"), dtrAgro2K.Item("CadigoProducto"), _
                                    dtrAgro2K.Item("Descripcion"), IIf(dtrAgro2K.Item("IGV") > 0, "Si", "No"), a, b, _
                                    dtrAgro2K.Item("ProdRegistro"))

                If Microsoft.VisualBasic.Right(txtNumeroFactura.Text, 1) = "A" Then
                    TextBox9.Text = Format(ConvierteADouble(dtrAgro2K.Item("SubTotal")) / dblTipoCambio, "#,##0.#0")
                    TextBox10.Text = Format(ConvierteADouble(dtrAgro2K.Item("Impuesto")) / dblTipoCambio, "#,##0.#0")
                    TextBox11.Text = Format(ConvierteADouble(dtrAgro2K.Item("Retencion")) / dblTipoCambio, "#,##0.#0")
                    TextBox12.Text = Format(ConvierteADouble(dtrAgro2K.Item("Total")) / dblTipoCambio, "#,##0.#0")
                Else
                    TextBox9.Text = Format(dtrAgro2K.Item("SubTotal"), "#,##0.#0")
                    TextBox10.Text = Format(dtrAgro2K.Item("Impuesto"), "#,##0.#0")
                    TextBox11.Text = Format(dtrAgro2K.Item("Retencion"), "#,##0.#0")
                    TextBox12.Text = Format(dtrAgro2K.Item("Total"), "#,##0.#0")
                End If
                If dtrAgro2K.Item("IdEstado") = 1 Then
                    Label16.Visible = True
                Else
                    Label16.Visible = False
                End If
            End While
        ElseIf intTipoFactura = 4 Then
            inExisteFactura = 0
            While dtrAgro2K.Read
                inExisteFactura = 1
                txtNumeroFactura.Text = dtrAgro2K.Item("NumeroDocumento")
            End While
            DPkFechaFactura.Value = dteFechaIng
        End If
        dtrAgro2K.Close()
        Me.Cursor = Cursors.Default
        If intTipoFactura = 2 Or intTipoFactura = 3 Then
            txtNumeroFactura.Focus()
            txtNumeroFactura.SelectAll()
        End If

    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNumeroFactura.KeyDown, txtProducto.KeyDown, txtCantidad.KeyDown, txtPrecio.KeyDown, ddlTipoPrecio.KeyDown, ddlSerie.KeyDown, DPkFechaFactura.KeyDown, cbeAgenciaDestino.KeyDown

        If e.KeyCode = Keys.Enter Then
            intTipoFactura = CInt(Label18.Text)
            lngRegAgencia = CInt(Label19.Text)
            Select Case sender.name.ToString
                Case "DPkFechaFactura"
                    Select Case intTipoFactura
                        Case 1, 2 : ddlSerie.Focus()
                            'txtVendedor.Focus()
                        Case 3, 4, 5, 6 : ddlSerie.Focus()
                        Case 7, 8 : ddlSerie.Focus() 'txtNumeroFactura.Focus()
                    End Select
                Case "txtNumeroFactura"
                    Select Case intTipoFactura
                        Case 4 : ExtraerFactura()  'Consulta para Anular Pedidos
                            If txtNumeroFactura.Text = "" Then
                                MsgBox("El Número Ingresado no Pertenece a un Pedido Realizado o el Pedido está Anulado.", MsgBoxStyle.Information, "Pedido No Emitido o Anulado")
                                Limpiar()
                                ddlSerie.Focus()
                                'txtNumeroFactura.Focus()
                                Exit Sub
                            End If
                        Case 1 'ExtraerFactura()  'Antes de Guardar el Pedido Verificar que no Exista 
                            'If inExisteFactura = 1 Then
                            '    'If txtNumeroFactura.Text <> "" Then
                            '    MsgBox("El Número Ingresado ya Pertenece a un Pedido Realizado o el Pedido está Anulado.", MsgBoxStyle.Information, "Pedido Emitido o Anulado")
                            '    txtNumeroFactura.Focus()
                            '    txtNumeroFactura.Text = ""
                            '    Exit Sub
                            'End If
                            'txtNumeroFactura.Text = strFacturas
                            txtCantidad.Focus()
                        Case 2, 3 : ExtraerFactura()  'Consulta de Pedidos
                            If txtNumeroFactura.Text = "" Then
                                MsgBox("El Número Ingresado no Pertenece a un Pedido Realizado.", MsgBoxStyle.Information, "Pedio No Emitido")
                                Limpiar()
                                txtNumeroFactura.Focus()
                                Exit Sub
                            End If
                    End Select
                Case "ddlSerie"
                    Select Case intTipoFactura
                        Case 1 : txtCantidad.Focus()
                            'Case 2 : txtNumeroFactura.Focus()
                        Case 2, 3, 4 : txtNumeroFactura.Focus()
                        Case Else
                            If cbeAgenciaDestino.Enabled = True Then
                                cbeAgenciaDestino.Focus()
                            Else
                                txtCantidad.Focus()
                            End If
                    End Select
                Case "txtProducto"
                    blnUbicar = False
                    If UbicarProducto(txtProducto.Text) = False Then
                        MsgBox("El Código de Producto no está registrado", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                        txtProducto.Focus()
                        Exit Sub
                    End If
                    'ddlRetencion.Focus()
                    ddlTipoPrecio.Focus()
                Case "txtCantidad"
                    If dgvDetalle.Rows.Count > 0 And Trim(txtCantidad.Text) = "0" Then
                        If intTipoFactura = 1 Or intTipoFactura = 4 Then
                            'Guardar()
                            Exit Sub
                        End If
                    Else
                        txtProducto.Focus()
                    End If
                Case "cbeAgenciaDestino"
                    txtCantidad.Focus()
                    'Case "ComboBox1" : Label17.Text = CStr(Format(dblRetParam * 100, "#,##0.#0")) & "%" : ComboBox2.Focus() : ComboBox2.SelectedIndex = 0 : UbicarPrecio()
                Case "ddlRetencion" : Label17.Text = CStr(Format(dblRetParam * 100, "#,##0.#0")) & "%" : ddlTipoPrecio.Focus() : IIf(intFechaCambioFactura > 0, ddlTipoPrecio.SelectedIndex = 2, ddlTipoPrecio.SelectedIndex = 0) : UbicarPrecio()
                Case "ddlTipoPrecio" : UbicarPrecio() : txtPrecio.Focus()
                Case "txtPrecio"
                    If dgvDetalle.Rows.Count > 15 Then
                        MsgBox("Cantidad maxima para una Requisa es 16 Item", MsgBoxStyle.Critical, "Favor validar")
                        DPkFechaFactura.Focus()
                        Exit Sub
                    End If
                    If ConvierteADouble(txtCantidad.Text) > 0 Then
                        DPkFechaFactura.Focus()
                        dgvDetalle.Rows.Add(Format(CDbl(txtCantidad.Text), "####0.#0"), UCase(strUnidad), UCase(txtProducto.Text),
                                            UCase(strDescrip), IIf(intImpuesto = 0, "No", "Si"), txtPrecio.Text,
                                            Format(ConvierteADouble(txtPrecio.Text) * ConvierteADouble(txtCantidad.Text), "#,##0.#0"),
                                            lngRegistro, Format(CDbl(txtPrecio.Text), "#,##0.#0"), ddlTipoPrecio.SelectedIndex)

                        TextBox9.Text = Format(Format((ConvierteADouble(txtPrecio.Text) * ConvierteADouble(txtCantidad.Text)), "#,##0.#0") + ConvierteADouble(TextBox9.Text), "#,##0.#0")
                        If intImpuesto = 0 Then
                            TextBox10.Text = Format(ConvierteADouble(TextBox10.Text), "#,##0.#0")
                        ElseIf intImpuesto = 1 Then
                            TextBox10.Text = Format(Format((Format((ConvierteADouble(txtPrecio.Text) * ConvierteADouble(txtCantidad.Text)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + ConvierteADouble(TextBox10.Text), "#,##0.#0")
                        End If
                        TextBox11.Text = "0.00"
                        TextBox12.Text = Format(ConvierteADouble(TextBox9.Text) + ConvierteADouble(TextBox10.Text) - ConvierteADouble(TextBox11.Text), "#,##0.#0")
                        Limpiar2()
                    Else
                        MsgBox("No puede vender un producto con cantidad 0.00", MsgBoxStyle.Critical, "Error de Cantidad")
                        txtCantidad.Focus()
                    End If
            End Select
        End If

    End Sub

    Sub Guardar()
        Dim objMaestroPedidos As SEMaestroPedidos
        Dim Resultado As Object() = New Object(4) {}
        Dim lstDetallePedidos As List(Of SEDetallePedidos) = Nothing
        Dim lsFechaInicio As String = String.Empty
        Dim lsFechaFin As String = String.Empty
        Dim objReqCampo As Object = Nothing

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
        For intIncr = 0 To dgvDetalle.Rows.Count - 1
            If IsNumeric(dgvDetalle.Rows(intIncr).Cells("Cantidad").Value) = False Then
                MsgBox("No es un valor numerico la cantidad a vender", MsgBoxStyle.Critical, "Error de Dato")
                Exit Sub
            ElseIf CDbl(dgvDetalle.Rows(intIncr).Cells("Cantidad").Value) <= 0 Then
                MsgBox("La cantidad a vender debe ser mayor que 0", MsgBoxStyle.Critical, "Error de Dato")
                Exit Sub
            End If
        Next intIncr
        strNombreSucursal = cbeAgenciaDestino.SelectedItem("Descripcion").ToString()
        Dim frmNew As New actrptViewer
        If CInt(txtNumeroVendedor.Text) = -1 Then
            MsgBox("Tiene que digitar y presionar <Enter> después del código del vendedor.", MsgBoxStyle.Critical, "Error de Ingreso")
            txtNumeroVendedor.Focus()
            Exit Sub
        End If
        intResp = 0
        intImprimir = 0
        If intTipoFactura = 1 Then        ' Del Día
            If lngRegAgencia = 1 Then
                intResp = MsgBox("¿Desea imprimir el Pedido en este momento?", MsgBoxStyle.YesNoCancel + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question, "Impresión de Pedidos")
            Else
                intResp = MsgBox("¿Desea imprimir el Pedido en este momento?", MsgBoxStyle.YesNoCancel + MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Question, "Impresión de Pedidos")
            End If
            If intResp = 2 Then     'Cancelar
                txtCantidad.Focus()
                Exit Sub
            ElseIf intResp = 6 Then 'Yes
                intImprimir = 0
            ElseIf intResp = 7 Then 'No
                intImprimir = 1
            End If
        ElseIf intTipoFactura = 2 Or intTipoFactura = 3 Then    ' Imprimir Factura
            intResp = MsgBox("¿Desea imprimir el Pedido en este momento?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Question, "Ingreso de Pedidos")
            If intResp <> 6 Then 'Cancelar o No
                txtCantidad.Focus()
                Exit Sub
            ElseIf intResp = 6 Then 'Yes
                intImprimir = 0
            End If
        End If

        Me.Cursor = Cursors.WaitCursor
        intIncr = 0
        intIncr2 = 0
        intRptFactura = 0
        intRptInventario = 0
        intRptImpFactura = 0
        dblSubtotal = 0
        dblImpuesto = 0
        dblRetencion = 0
        dblTotal = 0
        strFecVencFact = ""
        'strVendedor = txtVendedor.Text + " " + txtNombreVendedor.Text
        strNumeroFact = ddlSerie.SelectedItem + txtNumeroFactura.Text
        'If intTipoFactura = 1 Or intTipoFactura = 4 Or intTipoFactura = 7 Or intTipoFactura = 8 Then
        If intTipoFactura = 1 Or intTipoFactura = 4 Then
            intDiaFact = Format(Now, "dd")
            strMesFact = Format(Now, "MMM")
            lngYearFact = Format(Now, "yyyy")
            lngFechaFactura = Format(Now, "yyyyMMdd")
        ElseIf intTipoFactura <> 1 And intTipoFactura <> 4 Then
            intDiaFact = Format(DPkFechaFactura.Value, "dd")
            strMesFact = Format(DPkFechaFactura.Value, "MMM")
            lngYearFact = Format(DPkFechaFactura.Value, "yyyy")
            lngFechaFactura = Format(DPkFechaFactura.Value, "yyyyMMdd")
        End If
        If intTipoFactura = 1 Or intTipoFactura = 2 Or intTipoFactura = 7 Or intTipoFactura = 9 Then
            strClienteFact = strNombreSucursal
            For intIncr = 0 To dgvDetalle.Rows.Count - 1
                For intIncr2 = 0 To 6
                    If intIncr2 = 5 Or intIncr2 = 6 Then
                        'arrContado(intIncr - 1, intIncr2) = "U$ " & MSFlexGrid2.Text   // TipoCambio
                        arrContado(intIncr, intIncr2) = dgvDetalle.Rows(intIncr).Cells(intIncr2).Value
                    Else
                        arrContado(intIncr, intIncr2) = dgvDetalle.Rows(intIncr).Cells(intIncr2).Value
                    End If
                Next intIncr2
            Next intIncr
        End If
        intRptImpFactura = 1

        dblSubtotal = ConvierteADouble(TextBox9.Text)
        dblImpuesto = ConvierteADouble(TextBox10.Text)
        dblRetencion = ConvierteADouble(TextBox11.Text)
        dblTotal = ConvierteADouble(TextBox12.Text)
        strValorFactCOR = ""
        strValorFactCOR = "C$ " & Format((dblTotal * dblTipoCambio), "#,##0.#0")

        Dim lngNumFecha As Long
        Try
            lngNumFecha = 0
            lngRegistro = 0
            lngNumFecha = Format(DPkFechaFactura.Value, "yyyyMMdd")

            objMaestroPedidos = New SEMaestroPedidos
            objMaestroPedidos.IdPedido = 0
            If IsNumeric((Microsoft.VisualBasic.Left(txtNumeroFactura.Text, 1))) = False Then
                objMaestroPedidos.NumeroDocumento = txtNumeroFactura.Text
            Else
                objMaestroPedidos.NumeroDocumento = ddlSerie.SelectedItem & txtNumeroFactura.Text
            End If
            objMaestroPedidos.NumFechaIng = lngNumFecha
            objMaestroPedidos.FechaIngreso = Format(DPkFechaFactura.Value, "dd-MMM-yyyy")
            'objMaestroPedidos.FechaIngresoReg = DPkFechaFactura.Value.Now
            objMaestroPedidos.FechaIngresoReg = DateTime.Today()
            If intFechaCambioFactura > 0 Then
                objMaestroPedidos.SubTotal = Format((TextBox9.Text * dblTipoCambio), "#####0.#0")
            Else
                objMaestroPedidos.SubTotal = Format(ConvierteADouble(TextBox9.Text), "#####0.#0")
            End If
            If intFechaCambioFactura > 0 Then
                objMaestroPedidos.Impuesto = Format((TextBox10.Text * dblTipoCambio), "#####0.#0")
            Else
                objMaestroPedidos.Impuesto = Format(ConvierteADouble(TextBox10.Text), "#####0.#0")
            End If
            If intFechaCambioFactura > 0 Then
                objMaestroPedidos.Retencion = Format((TextBox11.Text * dblTipoCambio), "#####0.#0")
            Else
                objMaestroPedidos.Retencion = Format(ConvierteADouble(TextBox11.Text), "#####0.#0")
            End If
            If intFechaCambioFactura > 0 Then
                objMaestroPedidos.Total = Format((TextBox12.Text * dblTipoCambio), "#####0.#0")
            Else
                objMaestroPedidos.Total = Format(ConvierteADouble(TextBox12.Text), "#####0.#0")
            End If
            objMaestroPedidos.UserRegistro = lngRegUsuario
            objMaestroPedidos.AgenregistroOrigen = lngRegAgencia


            objMaestroPedidos.IdMovimiento = "PI"
            dblTipoCambio = 0
            dblTipoCambio = UbicarTipoCambio(lngNumFecha)
            objMaestroPedidos.TipoCambio = dblTipoCambio
            objMaestroPedidos.IdEstado = 0

            lstDetallePedidos = CargarDetallePedidos()

            If (objMaestroPedidos Is Nothing) And (lstDetallePedidos Is Nothing) Then
                MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar el Pedido", " Guardar Pedidos ", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            RNInventario.IngresaTransaccionPedidos(objMaestroPedidos, lstDetallePedidos, ddlSerie.Text)
            MessageBoxEx.Show("El Pedido Se Guardo Exitosamente..", " Guardar Pedidos ", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If intTipoFactura = 1 Then
                If intImprimir = 0 Then
                    IndicaImprimir = 1
                    strQuery = "ExtraerInventarioTraslado " & lngRegAgencia & ",'" & ddlSerie.SelectedItem & txtNumeroFactura.Text & "'," & 9
                    frmNew.Show()
                    If intImpresoraAsignada = 0 Then
                        frmNew.WindowState = FormWindowState.Minimized
                        frmNew.Close()
                    End If
                End If
            End If
            Limpiar()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar el Pedido", " Guardar Pedido ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Private Function CargarDetallePedidos() As List(Of SEDetallePedidos)
        Dim lstDetallePedidos As List(Of SEDetallePedidos) = Nothing
        Dim objDetallePedidos As SEDetallePedidos
        Dim i As Integer

        objDetallePedidos = New SEDetallePedidos()
        lstDetallePedidos = New List(Of SEDetallePedidos)
        Try
            If dgvDetalle.Rows.Count > 0 Then
                For i = 0 To dgvDetalle.Rows.Count - 1
                    objDetallePedidos.ProdRegistro = dgvDetalle.Rows(i).Cells("IdProducto").Value
                    objDetallePedidos.Cantidad = dgvDetalle.Rows(i).Cells("Cantidad").Value
                    objDetallePedidos.PrecioCosto = dgvDetalle.Rows(i).Cells("PrecioCosto").Value
                    objDetallePedidos.CostoUnitario = dgvDetalle.Rows(i).Cells("Valor").Value
                    objDetallePedidos.Total = dgvDetalle.Rows(i).Cells("Total").Value
                    'objDetallePedidos.IGV = dgvDetalle.Rows(i).Cells("Igv").Value
                    lstDetallePedidos.Add(New SEDetallePedidos(objDetallePedidos))
                Next
            End If
            Return lstDetallePedidos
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
        
        ddlSerie.SelectedIndex = -1
        ddlTipoPrecio.SelectedIndex = 2
        DPkFechaFactura.Focus()
        Select Case intTipoFactura
            Case 1 'ObtieneSeriexAgencia() ': txtNumeroFactura.Text = ExtraerNumeroFactura(lngRegAgencia, intTipoFactura, ddlSerie.SelectedItem)
            Case 2, 3 : BloquearCampos()
        End Select

        DPkFechaFactura.Focus()
        ObtieneSeriexAgencia()
        dgvDetalle.Rows.Clear()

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
        ddlTipoPrecio.SelectedIndex = 2
        txtCantidad.Focus()

    End Sub

    Sub BloquearCampos()

        For intIncr = 1 To txtCollection.Count - 1
            txtCollection.Item(intIncr).readonly = True
        Next
        DPkFechaFactura.Enabled = False
        'ddlRetencion.Enabled = False
        ddlTipoPrecio.Enabled = False
        'txtVendedor.ReadOnly = True
        'txtCliente.ReadOnly = True
        If intTipoFactura = 3 Or intTipoFactura = 2 Then
            txtNumeroFactura.ReadOnly = False
            'txtSerie.ReadOnly = False
        End If

    End Sub

    Sub Anular()
        Dim objMovTraslado As SEMovimientoInventarioEnc
        Dim Resultado As Object() = New Object(4) {}
        Dim lstMovTrasladoDet As List(Of SEMovimientoInventarioDet) = Nothing
        Dim lsFechaInicio As String = String.Empty
        Dim lsFechaFin As String = String.Empty
        Dim objReqCampo As Object = Nothing

        If Label16.Visible = True Then
            MsgBox("No puede anular una requisa anulada.  Veriique.", MsgBoxStyle.Critical, "Requisa Anulada")
            Exit Sub
        End If
        If Year(DPkFechaFactura.Value) = Year(Now) And Month(DPkFechaFactura.Value) = Month(Now) Then
        Else
            MsgBox("La requisa a anular no está en el mes.  No es permitido anularlo.", MsgBoxStyle.Critical, "Requisa Inválida")
            Exit Sub
        End If

        Dim lngNumFecha As Long
        Try
            lngNumFecha = 0
            lngNumFecha = Format(DPkFechaFactura.Value, "yyyyMMdd")

            objMovTraslado = New SEMovimientoInventarioEnc
            objMovTraslado.registro = 0
            If IsNumeric((Microsoft.VisualBasic.Left(txtNumeroFactura.Text, 1))) = False Then
                objMovTraslado.numero = txtNumeroFactura.Text
            Else
                objMovTraslado.numero = ddlSerie.SelectedItem & txtNumeroFactura.Text
            End If
            objMovTraslado.numfechaing = lngNumFecha
            objMovTraslado.fechaingreso = ""
            objMovTraslado.vendregistro = 0
            If intTipoFactura = 3 Then
                objMovTraslado.cliregistro = lngClienteContado
            ElseIf intTipoFactura = 6 Then
                objMovTraslado.cliregistro = CInt(txtNumeroCliente.Text)
            End If
            objMovTraslado.clinombre = ""

            objMovTraslado.subtotal = 0
            objMovTraslado.impuesto = 0
            objMovTraslado.retencion = 0
            If intFechaCambioFactura > 0 Then
                objMovTraslado.total = Format((TextBox12.Text * dblTipoCambio), "#####0.#0")
            Else
                objMovTraslado.total = Format(ConvierteADouble(TextBox12.Text), "#####0.#0")
            End If
            objMovTraslado.userregistro = 0
            objMovTraslado.agenregistroOrigen = lngRegAgencia
            objMovTraslado.impreso = 0
            objMovTraslado.deptregistro = 0
            objMovTraslado.negregistro = 0
            If intTipoFactura = 3 Then
                objMovTraslado.tipofactura = 0
            ElseIf intTipoFactura = 6 Then
                objMovTraslado.tipofactura = 1
            End If
            objMovTraslado.diascredito = 0
            objMovTraslado.tipocambio = 0
            objMovTraslado.status = 1
            objMovTraslado.IdMovimiento = "TO"
            objMovTraslado.agenregistroDestino = cbeAgenciaDestino.SelectedValue

            'lstMovTrasladoDet = CargarDetallePedidos()

            If (objMovTraslado Is Nothing) And (lstMovTrasladoDet Is Nothing) Then
                MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar la Requisa", " Guardar Traslados ", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            RNProduto.IngresaTransaccionTraslado(objMovTraslado, lstMovTrasladoDet, intTipoFactura)
            MsgBox("Requisa Anulada", MsgBoxStyle.Information, "Aplicación Satisfactoria")
            Limpiar()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para Anular la Requisa", " Anular Traslado ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default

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

    Sub UbicarPrecio()

        'If intFechaCambioFactura = 0 Then
        '    If ddlTipoPrecio.SelectedIndex = 2 Or ddlTipoPrecio.SelectedIndex = 3 Then
        '        MsgBox("El tipo de precio 3 y 4 no son válidos, unicamente el 1 y 2.", MsgBoxStyle.Critical, "Error de Tipo de Precio")
        '        ddlTipoPrecio.SelectedIndex = 0
        '        ddlTipoPrecio.Focus()
        '        Exit Sub
        '    End If
        'ElseIf intFechaCambioFactura > 0 Then
        '    If ddlTipoPrecio.SelectedIndex = 0 Or ddlTipoPrecio.SelectedIndex = 1 Then
        '        MsgBox("El tipo de precio 1 y 2 no son válidos, unicamente el 3 y 4.", MsgBoxStyle.Critical, "Error de Tipo de Precio")
        '        ddlTipoPrecio.SelectedIndex = 2
        '        ddlTipoPrecio.Focus()
        '        Exit Sub
        '    End If
        'End If
        strQuery = ""
        Select Case ddlTipoPrecio.SelectedIndex
            Case 0 : strQuery = "Select (case when P.Pvpc=0 then P.Pvpu else P.Pvpc end) from prm_Productos P Where P.Registro = " & lngRegistro & ""
            Case 1 : strQuery = "Select (case when P.Pvdc=0 then P.Pvdu else P.Pvdc end) from prm_Productos P Where P.Registro = " & lngRegistro & ""
            Case 2 : strQuery = "Select dbo.fnObtienePrecioCosto(P.registro) from prm_Productos P Where P.Registro = " & lngRegistro & ""
        End Select
        'Select Case ddlTipoPrecio.SelectedIndex
        '    Case 0 : strQuery = "Select P.Pvpc from prm_Productos P Where P.Registro = " & lngRegistro & ""
        '    Case 1 : strQuery = "Select P.Pvdc from prm_Productos P Where P.Registro = " & lngRegistro & ""
        '    Case 2 : strQuery = "Select P.Pvpu from prm_Productos P Where P.Registro = " & lngRegistro & ""
        '    Case 3 : strQuery = "Select P.Pvdu from prm_Productos P Where P.Registro = " & lngRegistro & ""
        'End Select
        'If (strQuery.Trim().Length <= 0) Then
        '    MsgBox("Favor seleccione el tipo precio", MsgBoxStyle.Critical)
        '    Exit Sub
        'End If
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
                    'Case 1 : txtVendedor.Text = strUbicar : UbicarVendedor(txtVendedor.Text)
                    '    If txtCliente.Visible = True Then
                    '        txtCliente.Focus()
                    '    Else
                    '        txtNombreCliente.Focus()
                    '    End If
                    'Case 2 : txtCliente.Text = strUbicar : UbicarCliente(txtCliente.Text)
                    '    If txtVendedor.Text = "" Then
                    '        MsgBox("El vendedor no está asignado a este cliente.", MsgBoxStyle.Critical, "Error de Asignación")
                    '        txtVendedor.Focus()
                    '    End If
                    Case 3 : txtProducto.Text = strUbicar : UbicarProducto(txtProducto.Text) : ddlTipoPrecio.Focus() ' ddlRetencion.Focus()
                    Case 4 : txtNumeroFactura.Text = strUbicar : ExtraerFactura()
                End Select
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
                    'Case 1 : txtVendedor.Text = strUbicar : UbicarVendedor(txtVendedor.Text)
                    '    If txtCliente.Visible = True Then
                    '        txtCliente.Focus()
                    '    Else
                    '        txtNombreCliente.Focus()
                    '    End If
                    'Case 2 : txtCliente.Text = strUbicar : UbicarCliente(txtCliente.Text)
                    '    If txtVendedor.Text = "" Then
                    '        MsgBox("El vendedor no está asignado a este cliente.", MsgBoxStyle.Critical, "Error de Asignación")
                    '        txtVendedor.Focus()
                    '    End If
                    Case 3 : txtProducto.Text = strUbicar : UbicarProducto(txtProducto.Text) : ddlTipoPrecio.Focus() 'ddlRetencion.Focus()
                    Case 4 : txtNumeroFactura.Text = strUbicar : ExtraerFactura()
                End Select
            End If
        End If

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlTipoPrecio.SelectedIndexChanged

        If sender.name = "ddlRentencion" Then
            Label17.Text = CStr(Format(dblRetParam * 100, "#,##0.#0")) & "%"
            If sender.selectedindex = 0 Then
                TextBox11.Text = "0.00"
                TextBox12.Text = Format(ConvierteADouble(TextBox9.Text) + ConvierteADouble(TextBox10.Text) - ConvierteADouble(TextBox11.Text), "#,##0.#0")
            ElseIf sender.selectedindex = 1 Then
                If intTipoFactura = 4 Or intTipoFactura = 8 Then
                    sender.selectedindex = 0
                Else
                    TextBox11.Text = Format(ConvierteADouble(TextBox9.Text) * dblRetParam, "#,##0.#0")
                    TextBox12.Text = Format(ConvierteADouble(TextBox9.Text) + ConvierteADouble(TextBox10.Text) - ConvierteADouble(TextBox11.Text), "#,##0.#0")
                End If
            End If
        ElseIf sender.name = "ComboBox2" And txtProducto.Text <> "" Then
            UbicarPrecio()
        End If

    End Sub

    Private Sub TextBox5_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        'txtNombreCliente.Text = StrConv(txtNombreCliente.Text, VbStrConv.ProperCase)

    End Sub

    Sub UbicarPendientes()

        Me.Cursor = Cursors.WaitCursor
        Dim cmdTmp As New SqlCommand("sp_ExtraerFactPend", cnnAgro2K)
        Dim prmTmp01 As New SqlParameter
        Dim prmTmp02 As New SqlParameter

        With prmTmp01
            .ParameterName = "@lngAgencia"
            .SqlDbType = SqlDbType.TinyInt
            .Value = lngRegAgencia
        End With
        With prmTmp02
            .ParameterName = "@intTipoFactura"
            .SqlDbType = SqlDbType.TinyInt
            .Value = intTipoFactura
        End With
        With cmdTmp
            .Parameters.Add(prmTmp01)
            .Parameters.Add(prmTmp02)
            .CommandType = CommandType.StoredProcedure
        End With

        If cmdTmp.Connection.State = ConnectionState.Open Then
            cmdTmp.Connection.Close()
        End If
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        cnnAgro2K.Open()
        cmdTmp.Connection = cnnAgro2K

        dtrAgro2K = cmdTmp.ExecuteReader
        While dtrAgro2K.Read
            txtNumeroFactura.Text = dtrAgro2K.GetValue(0)
            Exit While
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
        ExtraerFactura()
        'MSFlexGrid2.FormatString = "Cantidad   |<Unidad     |<Codigo     |<Producto                                                               |<Impuesto  |>Precio        |>Valor             |<|>|>|>"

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

    Private Sub TextBox18_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProducto.DoubleClick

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

    Private Sub MenuItem8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem8.Click

        If intTipoFactura = 2 Or intTipoFactura = 5 Then
            UbicarPendientes()
        End If

    End Sub

    Private Sub ddlSerie_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlSerie.SelectedIndexChanged
        sSerie = ddlSerie.SelectedItem
        If sSerie Is Nothing Then
            sSerie = String.Empty
        End If
        If intTipoFactura = 1 Then
            txtNumeroFactura.Text = sSerie + RNInventario.ObtieneNumeroPedido(lngRegAgencia, sSerie, 0)
        End If

    End Sub

    Private Sub txtCantidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCantidad.TextChanged

    End Sub

    Private Sub cmdOK_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        If dgvDetalle.Rows.Count <= 0 Then
            MsgBox("No se han Ingresado productos a Pedir", MsgBoxStyle.Critical, "Error de Datos")
            Exit Sub
        End If
        Guardar()

    End Sub

    Private Sub CmdAnular_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)
        'If MSFlexGrid2.Rows <= 1 Then
        If dgvDetalle.Rows.Count <= 0 Then
            MsgBox("No hay productos a anular", MsgBoxStyle.Critical, "Error de Datos")
            Exit Sub
        End If
        intResp = MsgBox("¿Está Seguro de Anular esta Requisa?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Confirmación de Anulación")
        If intResp = 6 Then
            Anular()
            MsgBox("Requisa ha sido Anulada Satisfactoriamente.", MsgBoxStyle.Exclamation, "Anulación de Requisa")
            ddlSerie.Focus()
        End If
    End Sub

    Private Sub cmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImprimir.Click
        intTipoFactura = CInt(Label18.Text)
        lngRegAgencia = CInt(Label19.Text)

        'If MSFlexGrid2.Rows <= 1 Then
        If dgvDetalle.Rows.Count <= 0 Then
            MsgBox("No hay productos a imprimir", MsgBoxStyle.Critical, "Error de Datos")
            txtCantidad.Focus()
            Exit Sub
        End If
        'Guardar()
    End Sub

    Private Sub cmdiLimpiar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiLimpiar.Click
        Limpiar()
    End Sub

    Private Sub cmdiSalir_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub

    Private Sub cmdBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Sub EliminarRegistroGrid()
        Dim dblCantidad As Double

        If dgvDetalle.Rows.Count > 0 Then
            intResp = MsgBox("¿Está Seguro de Eliminar el Registro?", MsgBoxStyle.YesNo + MsgBoxStyle.Critical, "Eliminación de Registros")

            If intResp = 6 Then

                dblCantidad = CDbl(dgvDetalle.CurrentRow.Cells("Cantidad").Value)
                TextBox9.Text = Format(CDbl(TextBox9.Text) - (dblCantidad * CDbl(dgvDetalle.CurrentRow.Cells("Valor").Value)), "#,##0.#0")
                If dgvDetalle.CurrentRow.Cells("Impuesto").Value = "Si" Then
                    TextBox10.Text = Format(CDbl(TextBox10.Text) - Format((CDbl(dgvDetalle.CurrentRow.Cells("Valor").Value) * dblPorcParam), "#,##0.#0"), "#,##0.#0")
                End If
                TextBox12.Text = Format(CDbl(TextBox9.Text) + CDbl(TextBox10.Text) - CDbl(TextBox11.Text), "#,##0.#0")
                dgvDetalle.Rows.Remove(dgvDetalle.CurrentRow)

            End If
        End If

    End Sub

    Private Sub dgvDetalle_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDetalle.CellEndEdit
        Dim i As Integer
        Dim TotalAnterior, ImpuestoAnterior As Double

        '        If dgvDetalle.CurrentCell.ColumnIndex = 0 Then
        If dgvDetalle.Columns.IndexOf(dgvDetalle.Columns("Cantidad")) = e.ColumnIndex Then
            dgvDetalle.CurrentRow.Cells("Total").Value = dgvDetalle.CurrentRow.Cells("Cantidad").Value * dgvDetalle.CurrentRow.Cells("Valor").Value
            TotalAnterior = 0
            TextBox9.Text = 0
            ImpuestoAnterior = 0
            TextBox10.Text = 0
            For i = 0 To dgvDetalle.Rows.Count - 1
                TotalAnterior = ConvierteADouble(TextBox9.Text)
                TextBox9.Text = Format(Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") + TotalAnterior, "#,##0.#0")
                If intImpuesto = 0 Then
                    TextBox10.Text = Format(CDbl(TextBox10.Text), "#,##0.#0")
                ElseIf intImpuesto = 1 Then
                    ImpuestoAnterior = ConvierteADouble(TextBox10.Text)
                    TextBox10.Text = Format(Format((Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + ImpuestoAnterior, "#,##0.#0")
                End If

                TextBox12.Text = Format(CDbl(TextBox9.Text) + CDbl(TextBox10.Text) - CDbl(TextBox11.Text), "#,##0.#0")

            Next
            Limpiar2()
            'ElseIf dgvDetalle.CurrentCell.ColumnIndex = 5 Then
        ElseIf dgvDetalle.Columns.IndexOf(dgvDetalle.Columns("Valor")) = e.ColumnIndex Then
            dgvDetalle.CurrentRow.Cells("Total").Value = dgvDetalle.CurrentRow.Cells("Cantidad").Value * dgvDetalle.CurrentRow.Cells("Valor").Value
            TotalAnterior = 0
            TextBox9.Text = 0
            ImpuestoAnterior = 0
            TextBox10.Text = 0
            For i = 0 To dgvDetalle.Rows.Count - 1
                TotalAnterior = ConvierteADouble(TextBox9.Text)
                TextBox9.Text = Format(Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") + TotalAnterior, "#,##0.#0")
                If intImpuesto = 0 Then
                    TextBox10.Text = Format(CDbl(TextBox10.Text), "#,##0.#0")
                ElseIf intImpuesto = 1 Then
                    ImpuestoAnterior = ConvierteADouble(TextBox10.Text)
                    TextBox10.Text = Format(Format((Format((CDbl(dgvDetalle.Rows(i).Cells("Valor").Value) * CDbl(dgvDetalle.Rows(i).Cells("Cantidad").Value)), "#,##0.#0") * dblPorcParam), "#,##0.#0") + ImpuestoAnterior, "#,##0.#0")
                End If

                TextBox12.Text = Format(CDbl(TextBox9.Text) + CDbl(TextBox10.Text) - CDbl(TextBox11.Text), "#,##0.#0")

            Next
            Limpiar2()
        End If
    End Sub

    Private Sub dgvDetalle_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgvDetalle.DoubleClick
        If intTipoFactura = 1 Or intTipoFactura = 4 Or intTipoFactura = 7 Or intTipoFactura = 8 Then
            EliminarRegistroGrid()
        End If
    End Sub

End Class
