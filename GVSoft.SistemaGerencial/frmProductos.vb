Imports System.Data.SqlClient
Imports System.Text
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades

Public Class frmProductos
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
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cntmnuProductosRg As System.Windows.Forms.ContextMenu
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem5 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem6 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem7 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem8 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem10 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem11 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem12 As System.Windows.Forms.MenuItem
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCodigoProducto As System.Windows.Forms.TextBox
    Friend WithEvents txtDescripcion As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents ddlEmpaque As System.Windows.Forms.ComboBox
    Friend WithEvents ddlUnidad As System.Windows.Forms.ComboBox
    Friend WithEvents ddlSubClase As System.Windows.Forms.ComboBox
    Friend WithEvents ddlClase As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtPVDU As System.Windows.Forms.TextBox
    Friend WithEvents txtPVPU As System.Windows.Forms.TextBox
    Friend WithEvents txtPVDC1 As System.Windows.Forms.TextBox
    Friend WithEvents txtPVPC1 As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents MenuItem13 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem14 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem15 As System.Windows.Forms.MenuItem
    Friend WithEvents ddlEstado As System.Windows.Forms.ComboBox
    Friend WithEvents ddlImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents txtRegistro As System.Windows.Forms.TextBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents ComboBox10 As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox9 As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox8 As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox7 As System.Windows.Forms.ComboBox
    Friend WithEvents MenuItem9 As System.Windows.Forms.MenuItem
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ddlProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox12 As System.Windows.Forms.ComboBox
    Friend WithEvents lblPrecioCostoCOR As System.Windows.Forms.Label
    Friend WithEvents lblPrecioCostoUSD As System.Windows.Forms.Label
    Friend WithEvents MenuItem16 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem17 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem18 As System.Windows.Forms.MenuItem
    Friend WithEvents UltraStatusBar1 As Infragistics.Win.UltraWinStatusBar.UltraStatusBar
    Friend WithEvents bHerramientas As DevComponents.DotNetBar.Bar
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdOK As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem3 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiLimpiar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiSalir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnListado As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents ControlContainerItem1 As DevComponents.DotNetBar.ControlContainerItem
    Friend WithEvents btnListadoProducto As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnPrecioCosto As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnlstPrecioMinorista As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnLstVentaMayorista As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem4 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents btnRegistros As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnPrimerRegistro As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnAnteriorRegistro As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnSiguienteRegistro As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnUltimoRegistro As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem5 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents btnIgual As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents txtCodigoProductoInterno As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtPrecioCostoCOR As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents txtPVPC As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents txtPVDC As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents txtPrecioCostoUSD As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents txtPrecioMinimoVenta As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label16 As Label
    Friend WithEvents txtPrcVentaPublico As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label17 As Label
    Friend WithEvents txtPrcVentaDistribuidor As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label18 As Label
    Friend WithEvents txtPrecioMinimoVentaUSD As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label19 As Label
    Friend WithEvents txtPorcentajeMinimo As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label20 As Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProductos))
        Dim EditorButtonImageOptions10 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject37 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject38 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject39 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject40 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject5 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject6 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject7 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject8 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject9 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject10 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject11 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject12 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject13 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject14 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject15 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject16 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject17 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject18 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject19 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject20 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions6 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject21 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject22 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject23 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject24 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions7 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject25 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject26 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject27 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject28 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions8 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject29 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject30 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject31 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject32 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim UltraStatusPanel3 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel()
        Dim UltraStatusPanel4 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtCodigoProductoInterno = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtRegistro = New System.Windows.Forms.TextBox()
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.txtCodigoProducto = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cntmnuProductosRg = New System.Windows.Forms.ContextMenu()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.MainMenu1 = New System.Windows.Forms.MainMenu(Me.components)
        Me.MenuItem1 = New System.Windows.Forms.MenuItem()
        Me.MenuItem2 = New System.Windows.Forms.MenuItem()
        Me.MenuItem3 = New System.Windows.Forms.MenuItem()
        Me.MenuItem4 = New System.Windows.Forms.MenuItem()
        Me.MenuItem5 = New System.Windows.Forms.MenuItem()
        Me.MenuItem6 = New System.Windows.Forms.MenuItem()
        Me.MenuItem7 = New System.Windows.Forms.MenuItem()
        Me.MenuItem8 = New System.Windows.Forms.MenuItem()
        Me.MenuItem10 = New System.Windows.Forms.MenuItem()
        Me.MenuItem11 = New System.Windows.Forms.MenuItem()
        Me.MenuItem13 = New System.Windows.Forms.MenuItem()
        Me.MenuItem14 = New System.Windows.Forms.MenuItem()
        Me.MenuItem15 = New System.Windows.Forms.MenuItem()
        Me.MenuItem9 = New System.Windows.Forms.MenuItem()
        Me.MenuItem16 = New System.Windows.Forms.MenuItem()
        Me.MenuItem17 = New System.Windows.Forms.MenuItem()
        Me.MenuItem18 = New System.Windows.Forms.MenuItem()
        Me.MenuItem12 = New System.Windows.Forms.MenuItem()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ComboBox12 = New System.Windows.Forms.ComboBox()
        Me.ddlProveedor = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ComboBox10 = New System.Windows.Forms.ComboBox()
        Me.ComboBox9 = New System.Windows.Forms.ComboBox()
        Me.ComboBox8 = New System.Windows.Forms.ComboBox()
        Me.ComboBox7 = New System.Windows.Forms.ComboBox()
        Me.ddlEmpaque = New System.Windows.Forms.ComboBox()
        Me.ddlUnidad = New System.Windows.Forms.ComboBox()
        Me.ddlSubClase = New System.Windows.Forms.ComboBox()
        Me.ddlClase = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtPorcentajeMinimo = New DevExpress.XtraEditors.SpinEdit()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtPrecioMinimoVentaUSD = New DevExpress.XtraEditors.SpinEdit()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtPrcVentaDistribuidor = New DevExpress.XtraEditors.SpinEdit()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtPrcVentaPublico = New DevExpress.XtraEditors.SpinEdit()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtPrecioMinimoVenta = New DevExpress.XtraEditors.SpinEdit()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtPrecioCostoUSD = New DevExpress.XtraEditors.SpinEdit()
        Me.txtPrecioCostoCOR = New DevExpress.XtraEditors.SpinEdit()
        Me.lblPrecioCostoUSD = New System.Windows.Forms.Label()
        Me.lblPrecioCostoCOR = New System.Windows.Forms.Label()
        Me.ddlEstado = New System.Windows.Forms.ComboBox()
        Me.ddlImpuesto = New System.Windows.Forms.ComboBox()
        Me.txtPVDU = New System.Windows.Forms.TextBox()
        Me.txtPVPU = New System.Windows.Forms.TextBox()
        Me.txtPVDC = New DevExpress.XtraEditors.SpinEdit()
        Me.txtPVPC = New DevExpress.XtraEditors.SpinEdit()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtPVDC1 = New System.Windows.Forms.TextBox()
        Me.txtPVPC1 = New System.Windows.Forms.TextBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.UltraStatusBar1 = New Infragistics.Win.UltraWinStatusBar.UltraStatusBar()
        Me.bHerramientas = New DevComponents.DotNetBar.Bar()
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem()
        Me.cmdOK = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem3 = New DevComponents.DotNetBar.LabelItem()
        Me.cmdiLimpiar = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem2 = New DevComponents.DotNetBar.LabelItem()
        Me.btnListado = New DevComponents.DotNetBar.ButtonItem()
        Me.btnListadoProducto = New DevComponents.DotNetBar.ButtonItem()
        Me.btnPrecioCosto = New DevComponents.DotNetBar.ButtonItem()
        Me.btnlstPrecioMinorista = New DevComponents.DotNetBar.ButtonItem()
        Me.btnLstVentaMayorista = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem4 = New DevComponents.DotNetBar.LabelItem()
        Me.btnRegistros = New DevComponents.DotNetBar.ButtonItem()
        Me.btnPrimerRegistro = New DevComponents.DotNetBar.ButtonItem()
        Me.btnAnteriorRegistro = New DevComponents.DotNetBar.ButtonItem()
        Me.btnSiguienteRegistro = New DevComponents.DotNetBar.ButtonItem()
        Me.btnUltimoRegistro = New DevComponents.DotNetBar.ButtonItem()
        Me.btnIgual = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem5 = New DevComponents.DotNetBar.LabelItem()
        Me.cmdiSalir = New DevComponents.DotNetBar.ButtonItem()
        Me.ControlContainerItem1 = New DevComponents.DotNetBar.ControlContainerItem()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.txtPorcentajeMinimo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrecioMinimoVentaUSD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrcVentaDistribuidor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrcVentaPublico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrecioMinimoVenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrecioCostoUSD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrecioCostoCOR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPVDC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPVPC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtCodigoProductoInterno)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.txtRegistro)
        Me.GroupBox1.Controls.Add(Me.txtDescripcion)
        Me.GroupBox1.Controls.Add(Me.txtCodigoProducto)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 98)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1034, 121)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos de los Productos"
        '
        'txtCodigoProductoInterno
        '
        Me.txtCodigoProductoInterno.Enabled = False
        Me.txtCodigoProductoInterno.Location = New System.Drawing.Point(117, 27)
        Me.txtCodigoProductoInterno.Name = "txtCodigoProductoInterno"
        Me.txtCodigoProductoInterno.Size = New System.Drawing.Size(300, 23)
        Me.txtCodigoProductoInterno.TabIndex = 0
        Me.txtCodigoProductoInterno.Tag = "Código asignado al producto"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(10, 61)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(103, 17)
        Me.Label15.TabIndex = 35
        Me.Label15.Text = "Código Barra"
        '
        'Label14
        '
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(533, 28)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(153, 18)
        Me.Label14.TabIndex = 33
        Me.Label14.Text = "<F5> AYUDA"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtRegistro
        '
        Me.txtRegistro.Location = New System.Drawing.Point(96, 28)
        Me.txtRegistro.Name = "txtRegistro"
        Me.txtRegistro.Size = New System.Drawing.Size(10, 23)
        Me.txtRegistro.TabIndex = 2
        Me.txtRegistro.TabStop = False
        Me.txtRegistro.Visible = False
        '
        'txtDescripcion
        '
        Me.txtDescripcion.Location = New System.Drawing.Point(117, 91)
        Me.txtDescripcion.MaxLength = 65
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(886, 23)
        Me.txtDescripcion.TabIndex = 2
        Me.txtDescripcion.Tag = "Descripción del código del producto ingresado"
        '
        'txtCodigoProducto
        '
        Me.txtCodigoProducto.Location = New System.Drawing.Point(117, 59)
        Me.txtCodigoProducto.Name = "txtCodigoProducto"
        Me.txtCodigoProducto.Size = New System.Drawing.Size(300, 23)
        Me.txtCodigoProducto.TabIndex = 1
        Me.txtCodigoProducto.Tag = "Código asignado al producto"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 91)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 17)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Descripción"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Código"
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
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3, Me.MenuItem4, Me.MenuItem11, Me.MenuItem12})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.Text = "Guardar"
        '
        'MenuItem2
        '
        Me.MenuItem2.Index = 1
        Me.MenuItem2.Text = "Cancelar"
        '
        'MenuItem3
        '
        Me.MenuItem3.Index = 2
        Me.MenuItem3.Text = "Limpiar"
        Me.MenuItem3.Visible = False
        '
        'MenuItem4
        '
        Me.MenuItem4.Index = 3
        Me.MenuItem4.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem5, Me.MenuItem6, Me.MenuItem7, Me.MenuItem8, Me.MenuItem10})
        Me.MenuItem4.Text = "Registros"
        '
        'MenuItem5
        '
        Me.MenuItem5.Index = 0
        Me.MenuItem5.Text = "Primero"
        '
        'MenuItem6
        '
        Me.MenuItem6.Index = 1
        Me.MenuItem6.Text = "Anterior"
        '
        'MenuItem7
        '
        Me.MenuItem7.Index = 2
        Me.MenuItem7.Text = "Siguiente"
        '
        'MenuItem8
        '
        Me.MenuItem8.Index = 3
        Me.MenuItem8.Text = "Ultimo"
        '
        'MenuItem10
        '
        Me.MenuItem10.Index = 4
        Me.MenuItem10.Text = "Igual"
        '
        'MenuItem11
        '
        Me.MenuItem11.Index = 4
        Me.MenuItem11.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem13, Me.MenuItem14, Me.MenuItem15, Me.MenuItem9, Me.MenuItem16, Me.MenuItem17, Me.MenuItem18})
        Me.MenuItem11.Text = "Listados"
        '
        'MenuItem13
        '
        Me.MenuItem13.Index = 0
        Me.MenuItem13.Text = "General"
        '
        'MenuItem14
        '
        Me.MenuItem14.Index = 1
        Me.MenuItem14.Text = "Detalle"
        '
        'MenuItem15
        '
        Me.MenuItem15.Index = 2
        Me.MenuItem15.Text = "Cambios"
        '
        'MenuItem9
        '
        Me.MenuItem9.Index = 3
        Me.MenuItem9.Text = "Listado de Precios"
        '
        'MenuItem16
        '
        Me.MenuItem16.Index = 4
        Me.MenuItem16.Text = "Listado de Precios Costo"
        '
        'MenuItem17
        '
        Me.MenuItem17.Index = 5
        Me.MenuItem17.Text = "Listado de precios de Venta Minorista"
        '
        'MenuItem18
        '
        Me.MenuItem18.Index = 6
        Me.MenuItem18.Text = "Listado de precios de Venta Mayorista"
        '
        'MenuItem12
        '
        Me.MenuItem12.Index = 5
        Me.MenuItem12.Text = "Salir"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ComboBox12)
        Me.GroupBox2.Controls.Add(Me.ddlProveedor)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.ComboBox10)
        Me.GroupBox2.Controls.Add(Me.ComboBox9)
        Me.GroupBox2.Controls.Add(Me.ComboBox8)
        Me.GroupBox2.Controls.Add(Me.ComboBox7)
        Me.GroupBox2.Controls.Add(Me.ddlEmpaque)
        Me.GroupBox2.Controls.Add(Me.ddlUnidad)
        Me.GroupBox2.Controls.Add(Me.ddlSubClase)
        Me.GroupBox2.Controls.Add(Me.ddlClase)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 227)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1034, 139)
        Me.GroupBox2.TabIndex = 48
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Datos de su Presentación"
        '
        'ComboBox12
        '
        Me.ComboBox12.Location = New System.Drawing.Point(230, 9)
        Me.ComboBox12.Name = "ComboBox12"
        Me.ComboBox12.Size = New System.Drawing.Size(29, 25)
        Me.ComboBox12.TabIndex = 62
        Me.ComboBox12.Text = "ComboBox11"
        Me.ComboBox12.Visible = False
        '
        'ddlProveedor
        '
        Me.ddlProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlProveedor.Location = New System.Drawing.Point(86, 102)
        Me.ddlProveedor.Name = "ddlProveedor"
        Me.ddlProveedor.Size = New System.Drawing.Size(909, 25)
        Me.ddlProveedor.TabIndex = 7
        Me.ddlProveedor.Tag = "Empaque asignado al producto"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 102)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(83, 17)
        Me.Label7.TabIndex = 60
        Me.Label7.Text = "Proveedor"
        '
        'ComboBox10
        '
        Me.ComboBox10.Location = New System.Drawing.Point(202, 9)
        Me.ComboBox10.Name = "ComboBox10"
        Me.ComboBox10.Size = New System.Drawing.Size(28, 25)
        Me.ComboBox10.TabIndex = 59
        Me.ComboBox10.Text = "ComboBox11"
        Me.ComboBox10.Visible = False
        '
        'ComboBox9
        '
        Me.ComboBox9.Location = New System.Drawing.Point(173, 9)
        Me.ComboBox9.Name = "ComboBox9"
        Me.ComboBox9.Size = New System.Drawing.Size(29, 25)
        Me.ComboBox9.TabIndex = 58
        Me.ComboBox9.Text = "ComboBox10"
        Me.ComboBox9.Visible = False
        '
        'ComboBox8
        '
        Me.ComboBox8.Location = New System.Drawing.Point(144, 9)
        Me.ComboBox8.Name = "ComboBox8"
        Me.ComboBox8.Size = New System.Drawing.Size(29, 25)
        Me.ComboBox8.TabIndex = 57
        Me.ComboBox8.Text = "ComboBox9"
        Me.ComboBox8.Visible = False
        '
        'ComboBox7
        '
        Me.ComboBox7.Location = New System.Drawing.Point(115, 9)
        Me.ComboBox7.Name = "ComboBox7"
        Me.ComboBox7.Size = New System.Drawing.Size(29, 25)
        Me.ComboBox7.TabIndex = 56
        Me.ComboBox7.Text = "ComboBox8"
        Me.ComboBox7.Visible = False
        '
        'ddlEmpaque
        '
        Me.ddlEmpaque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlEmpaque.Location = New System.Drawing.Point(606, 65)
        Me.ddlEmpaque.Name = "ddlEmpaque"
        Me.ddlEmpaque.Size = New System.Drawing.Size(391, 25)
        Me.ddlEmpaque.TabIndex = 6
        Me.ddlEmpaque.Tag = "Empaque asignado al producto"
        '
        'ddlUnidad
        '
        Me.ddlUnidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlUnidad.Location = New System.Drawing.Point(86, 65)
        Me.ddlUnidad.Name = "ddlUnidad"
        Me.ddlUnidad.Size = New System.Drawing.Size(441, 25)
        Me.ddlUnidad.TabIndex = 5
        Me.ddlUnidad.Tag = "Unidad asignada al producto"
        '
        'ddlSubClase
        '
        Me.ddlSubClase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlSubClase.Location = New System.Drawing.Point(606, 28)
        Me.ddlSubClase.Name = "ddlSubClase"
        Me.ddlSubClase.Size = New System.Drawing.Size(391, 25)
        Me.ddlSubClase.TabIndex = 4
        Me.ddlSubClase.Tag = "SubClase asignada al producto"
        '
        'ddlClase
        '
        Me.ddlClase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlClase.Location = New System.Drawing.Point(86, 28)
        Me.ddlClase.Name = "ddlClase"
        Me.ddlClase.Size = New System.Drawing.Size(441, 25)
        Me.ddlClase.TabIndex = 3
        Me.ddlClase.Tag = "Clase asignada al producto"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(532, 65)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(75, 17)
        Me.Label6.TabIndex = 49
        Me.Label6.Text = "Empaque"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 65)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 17)
        Me.Label5.TabIndex = 48
        Me.Label5.Text = "Unidad"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(527, 28)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 17)
        Me.Label4.TabIndex = 47
        Me.Label4.Text = "SubClase"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 28)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 17)
        Me.Label3.TabIndex = 46
        Me.Label3.Text = "Clase"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtPorcentajeMinimo)
        Me.GroupBox3.Controls.Add(Me.Label20)
        Me.GroupBox3.Controls.Add(Me.txtPrecioMinimoVentaUSD)
        Me.GroupBox3.Controls.Add(Me.Label19)
        Me.GroupBox3.Controls.Add(Me.txtPrcVentaDistribuidor)
        Me.GroupBox3.Controls.Add(Me.Label18)
        Me.GroupBox3.Controls.Add(Me.txtPrcVentaPublico)
        Me.GroupBox3.Controls.Add(Me.Label17)
        Me.GroupBox3.Controls.Add(Me.txtPrecioMinimoVenta)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.txtPrecioCostoUSD)
        Me.GroupBox3.Controls.Add(Me.txtPrecioCostoCOR)
        Me.GroupBox3.Controls.Add(Me.lblPrecioCostoUSD)
        Me.GroupBox3.Controls.Add(Me.lblPrecioCostoCOR)
        Me.GroupBox3.Controls.Add(Me.ddlEstado)
        Me.GroupBox3.Controls.Add(Me.ddlImpuesto)
        Me.GroupBox3.Controls.Add(Me.txtPVDU)
        Me.GroupBox3.Controls.Add(Me.txtPVPU)
        Me.GroupBox3.Controls.Add(Me.txtPVDC)
        Me.GroupBox3.Controls.Add(Me.txtPVPC)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.Label12)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(0, 369)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(1034, 214)
        Me.GroupBox3.TabIndex = 49
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Datos de su Precios"
        '
        'txtPorcentajeMinimo
        '
        Me.txtPorcentajeMinimo.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPorcentajeMinimo.Location = New System.Drawing.Point(889, 35)
        Me.txtPorcentajeMinimo.Name = "txtPorcentajeMinimo"
        Me.txtPorcentajeMinimo.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPorcentajeMinimo.Properties.Appearance.Options.UseFont = True
        Me.txtPorcentajeMinimo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions10, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject37, SerializableAppearanceObject38, SerializableAppearanceObject39, SerializableAppearanceObject40, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPorcentajeMinimo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPorcentajeMinimo.Properties.Mask.EditMask = "N"
        Me.txtPorcentajeMinimo.Size = New System.Drawing.Size(126, 24)
        Me.txtPorcentajeMinimo.TabIndex = 72
        Me.txtPorcentajeMinimo.Tag = "Porcentaje Ganancia Venta Publico"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(756, 35)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(127, 17)
        Me.Label20.TabIndex = 71
        Me.Label20.Text = "% Precio Minimo"
        '
        'txtPrecioMinimoVentaUSD
        '
        Me.txtPrecioMinimoVentaUSD.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrecioMinimoVentaUSD.Enabled = False
        Me.txtPrecioMinimoVentaUSD.Location = New System.Drawing.Point(538, 65)
        Me.txtPrecioMinimoVentaUSD.Name = "txtPrecioMinimoVentaUSD"
        Me.txtPrecioMinimoVentaUSD.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrecioMinimoVentaUSD.Properties.Appearance.Options.UseFont = True
        Me.txtPrecioMinimoVentaUSD.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrecioMinimoVentaUSD.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrecioMinimoVentaUSD.Properties.Mask.EditMask = "N"
        Me.txtPrecioMinimoVentaUSD.Size = New System.Drawing.Size(126, 24)
        Me.txtPrecioMinimoVentaUSD.TabIndex = 68
        Me.txtPrecioMinimoVentaUSD.Tag = "Precio de Venta al Público en Córdobas"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(344, 65)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(191, 17)
        Me.Label19.TabIndex = 67
        Me.Label19.Text = "Precio Mínimo Venta US$"
        '
        'txtPrcVentaDistribuidor
        '
        Me.txtPrcVentaDistribuidor.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrcVentaDistribuidor.Location = New System.Drawing.Point(889, 125)
        Me.txtPrcVentaDistribuidor.Name = "txtPrcVentaDistribuidor"
        Me.txtPrcVentaDistribuidor.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrcVentaDistribuidor.Properties.Appearance.Options.UseFont = True
        Me.txtPrcVentaDistribuidor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject5, SerializableAppearanceObject6, SerializableAppearanceObject7, SerializableAppearanceObject8, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrcVentaDistribuidor.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrcVentaDistribuidor.Properties.Mask.EditMask = "N"
        Me.txtPrcVentaDistribuidor.Size = New System.Drawing.Size(126, 24)
        Me.txtPrcVentaDistribuidor.TabIndex = 66
        Me.txtPrcVentaDistribuidor.Tag = "Porcentaje Ganancia Venta Publico"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(668, 125)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(231, 17)
        Me.Label18.TabIndex = 65
        Me.Label18.Text = "% Ganancia Venta Distribuidor"
        '
        'txtPrcVentaPublico
        '
        Me.txtPrcVentaPublico.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrcVentaPublico.Location = New System.Drawing.Point(889, 91)
        Me.txtPrcVentaPublico.Name = "txtPrcVentaPublico"
        Me.txtPrcVentaPublico.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrcVentaPublico.Properties.Appearance.Options.UseFont = True
        Me.txtPrcVentaPublico.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions3, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject9, SerializableAppearanceObject10, SerializableAppearanceObject11, SerializableAppearanceObject12, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrcVentaPublico.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrcVentaPublico.Properties.Mask.EditMask = "N"
        Me.txtPrcVentaPublico.Size = New System.Drawing.Size(126, 24)
        Me.txtPrcVentaPublico.TabIndex = 64
        Me.txtPrcVentaPublico.Tag = "Porcentaje Ganancia Venta Publico"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(695, 91)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(200, 17)
        Me.Label17.TabIndex = 63
        Me.Label17.Text = "% Ganancia Venta Publico"
        '
        'txtPrecioMinimoVenta
        '
        Me.txtPrecioMinimoVenta.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrecioMinimoVenta.Enabled = False
        Me.txtPrecioMinimoVenta.Location = New System.Drawing.Point(208, 65)
        Me.txtPrecioMinimoVenta.Name = "txtPrecioMinimoVenta"
        Me.txtPrecioMinimoVenta.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrecioMinimoVenta.Properties.Appearance.Options.UseFont = True
        Me.txtPrecioMinimoVenta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions4, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject13, SerializableAppearanceObject14, SerializableAppearanceObject15, SerializableAppearanceObject16, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrecioMinimoVenta.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrecioMinimoVenta.Properties.Mask.EditMask = "N"
        Me.txtPrecioMinimoVenta.Size = New System.Drawing.Size(126, 24)
        Me.txtPrecioMinimoVenta.TabIndex = 62
        Me.txtPrecioMinimoVenta.Tag = "Precio de Venta al Público en Córdobas"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(28, 65)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(180, 17)
        Me.Label16.TabIndex = 61
        Me.Label16.Text = "Precio Mínimo Venta C$"
        '
        'txtPrecioCostoUSD
        '
        Me.txtPrecioCostoUSD.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrecioCostoUSD.Enabled = False
        Me.txtPrecioCostoUSD.Location = New System.Drawing.Point(538, 35)
        Me.txtPrecioCostoUSD.Name = "txtPrecioCostoUSD"
        Me.txtPrecioCostoUSD.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrecioCostoUSD.Properties.Appearance.Options.UseFont = True
        Me.txtPrecioCostoUSD.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions5, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject17, SerializableAppearanceObject18, SerializableAppearanceObject19, SerializableAppearanceObject20, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrecioCostoUSD.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrecioCostoUSD.Properties.Mask.EditMask = "N"
        Me.txtPrecioCostoUSD.Size = New System.Drawing.Size(126, 24)
        Me.txtPrecioCostoUSD.TabIndex = 60
        Me.txtPrecioCostoUSD.Tag = "Precio Costo Dólares"
        '
        'txtPrecioCostoCOR
        '
        Me.txtPrecioCostoCOR.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPrecioCostoCOR.Location = New System.Drawing.Point(208, 35)
        Me.txtPrecioCostoCOR.Name = "txtPrecioCostoCOR"
        Me.txtPrecioCostoCOR.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPrecioCostoCOR.Properties.Appearance.Options.UseFont = True
        Me.txtPrecioCostoCOR.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions6, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject21, SerializableAppearanceObject22, SerializableAppearanceObject23, SerializableAppearanceObject24, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPrecioCostoCOR.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPrecioCostoCOR.Properties.Mask.EditMask = "N"
        Me.txtPrecioCostoCOR.Size = New System.Drawing.Size(126, 24)
        Me.txtPrecioCostoCOR.TabIndex = 57
        Me.txtPrecioCostoCOR.Tag = "Precio Costo Cordobas"
        '
        'lblPrecioCostoUSD
        '
        Me.lblPrecioCostoUSD.AutoSize = True
        Me.lblPrecioCostoUSD.Location = New System.Drawing.Point(400, 35)
        Me.lblPrecioCostoUSD.Name = "lblPrecioCostoUSD"
        Me.lblPrecioCostoUSD.Size = New System.Drawing.Size(135, 17)
        Me.lblPrecioCostoUSD.TabIndex = 56
        Me.lblPrecioCostoUSD.Text = "Precio Costo US$"
        '
        'lblPrecioCostoCOR
        '
        Me.lblPrecioCostoCOR.AutoSize = True
        Me.lblPrecioCostoCOR.Location = New System.Drawing.Point(83, 35)
        Me.lblPrecioCostoCOR.Name = "lblPrecioCostoCOR"
        Me.lblPrecioCostoCOR.Size = New System.Drawing.Size(124, 17)
        Me.lblPrecioCostoCOR.TabIndex = 55
        Me.lblPrecioCostoCOR.Text = "Precio Costo C$"
        '
        'ddlEstado
        '
        Me.ddlEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlEstado.Items.AddRange(New Object() {"activo", "inactivo", "eliminado"})
        Me.ddlEstado.Location = New System.Drawing.Point(538, 159)
        Me.ddlEstado.Name = "ddlEstado"
        Me.ddlEstado.Size = New System.Drawing.Size(126, 25)
        Me.ddlEstado.TabIndex = 13
        Me.ddlEstado.Tag = "Estado del registro"
        '
        'ddlImpuesto
        '
        Me.ddlImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlImpuesto.Items.AddRange(New Object() {"No", "Si"})
        Me.ddlImpuesto.Location = New System.Drawing.Point(208, 159)
        Me.ddlImpuesto.Name = "ddlImpuesto"
        Me.ddlImpuesto.Size = New System.Drawing.Size(126, 25)
        Me.ddlImpuesto.TabIndex = 10
        Me.ddlImpuesto.Tag = "Producto está sujeto a impuesto"
        '
        'txtPVDU
        '
        Me.txtPVDU.Enabled = False
        Me.txtPVDU.Location = New System.Drawing.Point(538, 125)
        Me.txtPVDU.Name = "txtPVDU"
        Me.txtPVDU.Size = New System.Drawing.Size(126, 23)
        Me.txtPVDU.TabIndex = 15
        Me.txtPVDU.Tag = "Precio de Venta al Distribuidor en Dólares"
        Me.txtPVDU.Text = "0.00"
        Me.txtPVDU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPVPU
        '
        Me.txtPVPU.Enabled = False
        Me.txtPVPU.Location = New System.Drawing.Point(538, 95)
        Me.txtPVPU.Name = "txtPVPU"
        Me.txtPVPU.Size = New System.Drawing.Size(126, 23)
        Me.txtPVPU.TabIndex = 14
        Me.txtPVPU.Tag = "Precio de Venta al Público en Dólares"
        Me.txtPVPU.Text = "0.00"
        Me.txtPVPU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPVDC
        '
        Me.txtPVDC.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPVDC.Location = New System.Drawing.Point(208, 125)
        Me.txtPVDC.Name = "txtPVDC"
        Me.txtPVDC.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPVDC.Properties.Appearance.Options.UseFont = True
        Me.txtPVDC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions7, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject25, SerializableAppearanceObject26, SerializableAppearanceObject27, SerializableAppearanceObject28, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPVDC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPVDC.Properties.Mask.EditMask = "N"
        Me.txtPVDC.Size = New System.Drawing.Size(126, 24)
        Me.txtPVDC.TabIndex = 59
        Me.txtPVDC.Tag = "Precio de Venta al Distribuidor en Córdobas"
        '
        'txtPVPC
        '
        Me.txtPVPC.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.txtPVPC.Location = New System.Drawing.Point(208, 95)
        Me.txtPVPC.Name = "txtPVPC"
        Me.txtPVPC.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtPVPC.Properties.Appearance.Options.UseFont = True
        Me.txtPVPC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, False, False, EditorButtonImageOptions8, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject29, SerializableAppearanceObject30, SerializableAppearanceObject31, SerializableAppearanceObject32, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.txtPVPC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.txtPVPC.Properties.Mask.EditMask = "N"
        Me.txtPVPC.Size = New System.Drawing.Size(126, 24)
        Me.txtPVPC.TabIndex = 58
        Me.txtPVPC.Tag = "Precio de Venta al Público en Córdobas"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(478, 163)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(58, 17)
        Me.Label13.TabIndex = 53
        Me.Label13.Text = "Estado"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(128, 163)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(73, 17)
        Me.Label12.TabIndex = 52
        Me.Label12.Text = "Impuesto"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(362, 125)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(174, 17)
        Me.Label11.TabIndex = 51
        Me.Label11.Text = "Precio Venta Dist. US$"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(343, 95)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(194, 17)
        Me.Label10.TabIndex = 50
        Me.Label10.Text = "Precio Venta Publico US$"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(46, 125)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(163, 17)
        Me.Label9.TabIndex = 49
        Me.Label9.Text = "Precio Venta Dist. C$"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(27, 95)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(183, 17)
        Me.Label8.TabIndex = 48
        Me.Label8.Text = "Precio Venta Publico C$"
        '
        'txtPVDC1
        '
        Me.txtPVDC1.Location = New System.Drawing.Point(261, 102)
        Me.txtPVDC1.Name = "txtPVDC1"
        Me.txtPVDC1.Size = New System.Drawing.Size(105, 22)
        Me.txtPVDC1.TabIndex = 12
        Me.txtPVDC1.Tag = "Precio de Venta al Distribuidor en Córdobas"
        Me.txtPVDC1.Text = "0.00"
        Me.txtPVDC1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPVDC1.Visible = False
        '
        'txtPVPC1
        '
        Me.txtPVPC1.Location = New System.Drawing.Point(150, 102)
        Me.txtPVPC1.Name = "txtPVPC1"
        Me.txtPVPC1.Size = New System.Drawing.Size(105, 22)
        Me.txtPVPC1.TabIndex = 11
        Me.txtPVPC1.Tag = "Precio de Venta al Público en Córdobas"
        Me.txtPVPC1.Text = "0.00"
        Me.txtPVPC1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPVPC1.Visible = False
        '
        'Timer1
        '
        '
        'UltraStatusBar1
        '
        Me.UltraStatusBar1.Location = New System.Drawing.Point(0, 617)
        Me.UltraStatusBar1.Name = "UltraStatusBar1"
        UltraStatusPanel4.Width = 400
        Me.UltraStatusBar1.Panels.AddRange(New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel() {UltraStatusPanel3, UltraStatusPanel4})
        Me.UltraStatusBar1.Size = New System.Drawing.Size(1095, 26)
        Me.UltraStatusBar1.TabIndex = 50
        Me.UltraStatusBar1.Text = "UltraStatusBar1"
        Me.UltraStatusBar1.ViewStyle = Infragistics.Win.UltraWinStatusBar.ViewStyle.Office2007
        '
        'bHerramientas
        '
        Me.bHerramientas.AntiAlias = True
        Me.bHerramientas.Dock = System.Windows.Forms.DockStyle.Top
        Me.bHerramientas.DockedBorderStyle = DevComponents.DotNetBar.eBorderType.DoubleLine
        Me.bHerramientas.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LabelItem1, Me.cmdOK, Me.LabelItem3, Me.cmdiLimpiar, Me.LabelItem2, Me.btnListado, Me.LabelItem4, Me.btnRegistros, Me.LabelItem5, Me.cmdiSalir})
        Me.bHerramientas.Location = New System.Drawing.Point(0, 0)
        Me.bHerramientas.MinimumSize = New System.Drawing.Size(0, 50)
        Me.bHerramientas.Name = "bHerramientas"
        Me.bHerramientas.Size = New System.Drawing.Size(1095, 75)
        Me.bHerramientas.Stretch = True
        Me.bHerramientas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.bHerramientas.TabIndex = 51
        Me.bHerramientas.TabStop = False
        Me.bHerramientas.Text = "Exportar"
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Text = " "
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
        'LabelItem2
        '
        Me.LabelItem2.Name = "LabelItem2"
        Me.LabelItem2.Text = " "
        '
        'btnListado
        '
        Me.btnListado.AutoExpandOnClick = True
        Me.btnListado.Image = CType(resources.GetObject("btnListado.Image"), System.Drawing.Image)
        Me.btnListado.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.btnListado.ImageListSizeSelection = DevComponents.DotNetBar.eButtonImageListSelection.Large
        Me.btnListado.Name = "btnListado"
        Me.btnListado.OptionGroup = "Listado de productos"
        Me.btnListado.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnListadoProducto, Me.btnPrecioCosto, Me.btnlstPrecioMinorista, Me.btnLstVentaMayorista})
        Me.btnListado.Text = "ListadoPrecio"
        Me.btnListado.Tooltip = "Listados de precios"
        '
        'btnListadoProducto
        '
        Me.btnListadoProducto.Image = CType(resources.GetObject("btnListadoProducto.Image"), System.Drawing.Image)
        Me.btnListadoProducto.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnListadoProducto.Name = "btnListadoProducto"
        Me.btnListadoProducto.Text = "Listado de productos"
        Me.btnListadoProducto.Tooltip = "Listado de productos"
        '
        'btnPrecioCosto
        '
        Me.btnPrecioCosto.Image = CType(resources.GetObject("btnPrecioCosto.Image"), System.Drawing.Image)
        Me.btnPrecioCosto.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnPrecioCosto.Name = "btnPrecioCosto"
        Me.btnPrecioCosto.Text = "Listado de precio costo"
        Me.btnPrecioCosto.Tooltip = "Listado de precio costo"
        '
        'btnlstPrecioMinorista
        '
        Me.btnlstPrecioMinorista.Image = CType(resources.GetObject("btnlstPrecioMinorista.Image"), System.Drawing.Image)
        Me.btnlstPrecioMinorista.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnlstPrecioMinorista.Name = "btnlstPrecioMinorista"
        Me.btnlstPrecioMinorista.Tag = "Listado de precios  de venta minorista"
        Me.btnlstPrecioMinorista.Text = "Listado de precios de venta minorista"
        Me.btnlstPrecioMinorista.Tooltip = "Listado de precios  de venta minorista"
        '
        'btnLstVentaMayorista
        '
        Me.btnLstVentaMayorista.Image = CType(resources.GetObject("btnLstVentaMayorista.Image"), System.Drawing.Image)
        Me.btnLstVentaMayorista.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnLstVentaMayorista.Name = "btnLstVentaMayorista"
        Me.btnLstVentaMayorista.Tag = "Listado de precios  de venta mayoristas"
        Me.btnLstVentaMayorista.Text = "Listado de precios  de venta mayoristas"
        Me.btnLstVentaMayorista.Tooltip = "Listado de precios  de venta mayorista"
        '
        'LabelItem4
        '
        Me.LabelItem4.Name = "LabelItem4"
        Me.LabelItem4.Text = " "
        '
        'btnRegistros
        '
        Me.btnRegistros.AutoExpandOnClick = True
        Me.btnRegistros.Image = CType(resources.GetObject("btnRegistros.Image"), System.Drawing.Image)
        Me.btnRegistros.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.btnRegistros.ImageListSizeSelection = DevComponents.DotNetBar.eButtonImageListSelection.Large
        Me.btnRegistros.Name = "btnRegistros"
        Me.btnRegistros.OptionGroup = "Recorre Registros"
        Me.btnRegistros.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnPrimerRegistro, Me.btnAnteriorRegistro, Me.btnSiguienteRegistro, Me.btnUltimoRegistro, Me.btnIgual})
        Me.btnRegistros.Text = "Recorre Registros"
        Me.btnRegistros.Tooltip = "Recorre Registros"
        '
        'btnPrimerRegistro
        '
        Me.btnPrimerRegistro.Image = CType(resources.GetObject("btnPrimerRegistro.Image"), System.Drawing.Image)
        Me.btnPrimerRegistro.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnPrimerRegistro.Name = "btnPrimerRegistro"
        Me.btnPrimerRegistro.Text = "Primer registro"
        Me.btnPrimerRegistro.Tooltip = "Primer registro"
        '
        'btnAnteriorRegistro
        '
        Me.btnAnteriorRegistro.Image = CType(resources.GetObject("btnAnteriorRegistro.Image"), System.Drawing.Image)
        Me.btnAnteriorRegistro.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnAnteriorRegistro.Name = "btnAnteriorRegistro"
        Me.btnAnteriorRegistro.Text = "Anterior registro"
        Me.btnAnteriorRegistro.Tooltip = "Anterior registro"
        '
        'btnSiguienteRegistro
        '
        Me.btnSiguienteRegistro.Image = CType(resources.GetObject("btnSiguienteRegistro.Image"), System.Drawing.Image)
        Me.btnSiguienteRegistro.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnSiguienteRegistro.Name = "btnSiguienteRegistro"
        Me.btnSiguienteRegistro.Tag = "Siguiente registro"
        Me.btnSiguienteRegistro.Text = "Siguiente registro"
        Me.btnSiguienteRegistro.Tooltip = "Siguiente registro"
        '
        'btnUltimoRegistro
        '
        Me.btnUltimoRegistro.Image = CType(resources.GetObject("btnUltimoRegistro.Image"), System.Drawing.Image)
        Me.btnUltimoRegistro.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnUltimoRegistro.Name = "btnUltimoRegistro"
        Me.btnUltimoRegistro.Tag = "Ultimo registro"
        Me.btnUltimoRegistro.Text = "Ultimo registro"
        Me.btnUltimoRegistro.Tooltip = "Ultimo registro"
        '
        'btnIgual
        '
        Me.btnIgual.Image = CType(resources.GetObject("btnIgual.Image"), System.Drawing.Image)
        Me.btnIgual.ImageFixedSize = New System.Drawing.Size(20, 20)
        Me.btnIgual.Name = "btnIgual"
        Me.btnIgual.Tag = "Igual"
        Me.btnIgual.Text = "Igual"
        Me.btnIgual.Tooltip = "Igual"
        '
        'LabelItem5
        '
        Me.LabelItem5.Name = "LabelItem5"
        Me.LabelItem5.Text = " "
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
        'ControlContainerItem1
        '
        Me.ControlContainerItem1.AllowItemResize = False
        Me.ControlContainerItem1.MenuVisibility = DevComponents.DotNetBar.eMenuVisibility.VisibleAlways
        Me.ControlContainerItem1.Name = "ControlContainerItem1"
        '
        'frmProductos
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
        Me.ClientSize = New System.Drawing.Size(1095, 643)
        Me.Controls.Add(Me.bHerramientas)
        Me.Controls.Add(Me.UltraStatusBar1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmProductos"
        Me.Text = "frmProductos"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.txtPorcentajeMinimo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrecioMinimoVentaUSD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrcVentaDistribuidor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrcVentaPublico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrecioMinimoVenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrecioCostoUSD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrecioCostoCOR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPVDC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPVPC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    Dim strCambios(13) As String
    Public cboCollection As New Collection
    Public txtCollection As New Collection
    Private strCodigoInternoTmp As String = String.Empty
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmProductos"
    Private Sub frmProductos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        Try
            blnClear = False
            'CreateMyContextMenu()
            cboCollection.Add(ddlClase)
            cboCollection.Add(ddlSubClase)
            cboCollection.Add(ddlUnidad)
            cboCollection.Add(ddlEmpaque)
            cboCollection.Add(ddlImpuesto)
            cboCollection.Add(ddlEstado)
            cboCollection.Add(ComboBox7)
            cboCollection.Add(ComboBox8)
            cboCollection.Add(ComboBox9)
            cboCollection.Add(ComboBox10)
            cboCollection.Add(ddlProveedor)
            cboCollection.Add(ComboBox12)
            txtCollection.Add(txtCodigoProducto)
            txtCollection.Add(txtDescripcion)
            txtCollection.Add(txtPVPC)
            txtCollection.Add(txtPVDC)
            txtCollection.Add(txtPVPU)
            txtCollection.Add(txtPVDU)
            txtCollection.Add(txtRegistro)
            txtCollection.Add(txtCodigoProductoInterno)
            Iniciar()
            Limpiar()
            intModulo = 11
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
            Exit Sub
        End Try
    End Sub

    Private Sub ObtengoDatosListadoAyuda()
        Try
            If blnUbicar = True Then
                blnUbicar = False
                'Timer1.Enabled = False
                If strUbicar <> "" Then
                    txtCodigoProducto.Text = strUbicar
                    MoverRegistro("Igual")
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub
    Private Sub frmProductos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        Try
            If e.KeyCode = Keys.Escape Then
                Me.Close()
            ElseIf e.KeyCode = Keys.F3 Then
                Guardar()
            ElseIf e.KeyCode = Keys.F4 Then
                Limpiar()
            ElseIf e.KeyCode = Keys.F5 Then
                intListadoAyuda = 3
                Dim frmNew As New frmListadoAyuda
                'Timer1.Interval = 200
                'Timer1.Enabled = True
                frmNew.ShowDialog()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
            Exit Sub
        End Try
    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click, MenuItem2.Click, MenuItem3.Click, MenuItem4.Click, MenuItem5.Click, MenuItem6.Click, MenuItem7.Click, MenuItem8.Click, MenuItem9.Click, MenuItem10.Click, MenuItem11.Click, MenuItem12.Click, MenuItem13.Click, MenuItem14.Click, MenuItem15.Click

        Try


            Select Case sender.text.ToString
                Case "Guardar" : Guardar()
                Case "Cancelar", "Limpiar" : Limpiar()
                Case "Salir" : Me.Close()
                Case "Primero", "Anterior", "Siguiente", "Ultimo", "Igual" : MoverRegistro(sender.text)
                Case "General"
                    Dim frmNew As New frmGeneral
                    lngRegistro = txtRegistro.Text
                    frmNew.ShowDialog()
                Case "Cambios"
                    Dim frmNew As New frmBitacora
                    lngRegistro = txtRegistro.Text
                    frmNew.ShowDialog()
                Case "Detalle"
                    lngRegistro = txtRegistro.Text
                    Dim frmNew As New frmProductoDetalle
                    frmNew.ShowDialog()
                'Case "Reporte"
                Case "Listado de Precios"
                    intModulo = 11
                    Dim frmNew As New actrptViewer
                    intRptFactura = 30
                    strQuery = "exec sp_Reportes " & intModulo & " "
                    frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
                    frmNew.Show()
            End Select
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
            Exit Sub
        End Try
    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)
    End Sub

    Sub Guardar()
        Me.Cursor = Cursors.WaitCursor
        Dim lnPrecioVentaPublicoUSD As Decimal = 0
        Dim lnPrecioVentaDistribuidorUSD As Decimal = 0
        Dim lnPrecioMinimoVentaUSD As Decimal = 0
        Dim lnPrecioCostoUSD As Decimal = 0
        Try
            Dim lngClase, lngSubClase, lngUnidad, lngEmpaque, lngProveedor As Byte
            CalculaCostosYPreciosVentas(String.Empty)
            If txtDescripcion.Text.Trim().Length <= 0 Then
                MsgBox("Favor digitar la descripción del producto. ", MsgBoxStyle.Critical, "Productos")
                Exit Sub
            End If
            If SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text) > SUConversiones.ConvierteADouble(txtPVDC.Text) Then
                MsgBox("El Precio de Venta al Distribuidor en Córdobas debe ser mayor que el precio mínimo de venta. Verifique.", MsgBoxStyle.Critical, "Producto")
                txtPrcVentaDistribuidor.Focus()
                Exit Sub
            End If
            If SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text) > SUConversiones.ConvierteADouble(txtPVPC.Text) Then
                MsgBox("El Precio de Venta al Público en Córdobas debe ser mayor que el precio mínimo de venta. Verifique.", MsgBoxStyle.Critical, "Producto")
                txtPrcVentaPublico.Focus()
                Exit Sub
            End If
            If SUConversiones.ConvierteADouble(txtPVPC.Text) > SUConversiones.ConvierteADouble(txtPVPC.Text) Then
                MsgBox("El Precio de Venta al Público en Córdobas no puede ser menor al precio de venta al distribuidor. Verifique.", MsgBoxStyle.Critical, "Producto")
                txtPrcVentaPublico.Focus()
                Exit Sub
            End If
            'If IsNumeric(txtPVDC.Text) = False Then
            '    txtPVDC.Text = "0.00"
            '    MsgBox("El Precio de Venta al Distribuidor en Córdobas debe ser Numerico. Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
            '    Exit Sub
            'End If
            'If IsNumeric(txtPVPU.Text) = False Then
            '    txtPVPU.Text = "0.00"
            '    MsgBox("El Precio de Venta al Público en Dólares debe ser Numerico. Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
            '    Exit Sub
            'End If
            'If IsNumeric(txtPVDU.Text) = False Then
            '    txtPVDU.Text = "0.00"
            '    MsgBox("El Precio de Venta al Distribuidor en Dólares debe ser Numerico. Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
            '    Exit Sub
            'End If
            'If IsNumeric(txtPrecioCostoCOR.Text) = False Then
            '    txtPrecioCostoCOR.Text = "0.00"
            '    MsgBox("El precio costo permitodo debe ser Numerico. Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
            '    Exit Sub
            'End If
            'If IsNumeric(txtPrecioCostoUSD.Text) = False Then
            '    txtPrecioCostoCOR.Text = "0.00"
            '    MsgBox("El precio costo permitodo debe ser Numerico. Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
            '    Exit Sub
            'End If
            lnPrecioVentaPublicoUSD = 0
            lnPrecioVentaDistribuidorUSD = 0
            lnPrecioMinimoVentaUSD = 0
            lnPrecioCostoUSD = 0

            lnPrecioVentaPublicoUSD = SUConversiones.ConvierteADecimal(txtPVPU.Text)
            lnPrecioVentaDistribuidorUSD = SUConversiones.ConvierteADecimal(txtPVDU.Text)
            lnPrecioMinimoVentaUSD = SUConversiones.ConvierteADecimal(txtPrecioMinimoVentaUSD.Text)
            lnPrecioCostoUSD = SUConversiones.ConvierteADecimal(txtPrecioCostoUSD.Text)

            If lnPrecioCostoUSD > lnPrecioVentaDistribuidorUSD Then
                MsgBox("El precio de venta al distribuidor no puede ser menor al precio costo.Favor Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
                Return
            End If
            If lnPrecioCostoUSD > lnPrecioVentaPublicoUSD Then
                MsgBox("El precio de venta al publico no puede ser menor al precio costo.Favor Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
                Return
            End If
            If lnPrecioMinimoVentaUSD > lnPrecioVentaDistribuidorUSD Then
                MsgBox("El precio de venta al distribuidor no puede ser menor al precio mínimo de venta.Favor Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
                Return
            End If
            If lnPrecioMinimoVentaUSD > lnPrecioVentaPublicoUSD Then
                MsgBox("El precio de venta al publico no puede ser menor al precio mínimo de venta.Favor Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
                Return
            End If
            If lnPrecioVentaDistribuidorUSD > lnPrecioVentaPublicoUSD Then
                MsgBox("El precio de venta al publico no puede ser menor al precio venta publico.Favor Verifique.", MsgBoxStyle.Critical, "Error en Ingreso de Datos")
                Return
            End If

            lngRegistro = 0
            lngClase = 0
            lngSubClase = 0
            lngUnidad = 0
            lngEmpaque = 0
            lngProveedor = 0
            ComboBox7.SelectedIndex = ddlClase.SelectedIndex
            lngClase = ComboBox7.SelectedItem
            ComboBox8.SelectedIndex = ddlSubClase.SelectedIndex
            lngSubClase = ComboBox8.SelectedItem
            ComboBox9.SelectedIndex = ddlUnidad.SelectedIndex
            lngUnidad = ComboBox9.SelectedItem
            ComboBox10.SelectedIndex = ddlEmpaque.SelectedIndex
            lngEmpaque = ComboBox10.SelectedItem
            ComboBox12.SelectedIndex = ddlProveedor.SelectedIndex
            lngProveedor = ComboBox12.SelectedItem
            ' CalculaCostosYPreciosVentas()
            intResp = 0
            dtrAgro2K = Nothing
            dtrAgro2K = RNProduto.IngresaProducto(SUConversiones.ConvierteAInt(txtCodigoProductoInterno.Text.Trim()), txtCodigoProducto.Text.Trim(), txtDescripcion.Text.Trim(),
                                                   lngClase, lngSubClase, lngUnidad, lngEmpaque, SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPVPC.Text), SUConversiones.ConvierteADouble(txtPVDC.Text), SUConversiones.ConvierteADouble(txtPVPU.Text), SUConversiones.ConvierteADouble(txtPVDU.Text),
                                                  SUConversiones.ConvierteADouble(ddlImpuesto.SelectedIndex), SUConversiones.ConvierteADouble(ddlEstado.SelectedIndex),
                                                  0, lngProveedor, SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text.Trim()), SUConversiones.ConvierteADouble(txtPrcVentaPublico.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPrcVentaDistribuidor.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioMinimoVentaUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPorcentajeMinimo.Text.Trim()))
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    intResp = MsgBox("Ya Existe Este Registro, ¿Desea Actualizarlo?", MsgBoxStyle.Information + MsgBoxStyle.YesNo)
                    lngRegistro = txtRegistro.Text
                    'cmdTmp.Parameters(0).Value = lngRegistro
                    dtrAgro2K = Nothing
                    dtrAgro2K = RNProduto.IngresaProducto(lngRegistro, txtCodigoProducto.Text.Trim(), txtDescripcion.Text.Trim(),
                                                   lngClase, lngSubClase, lngUnidad, lngEmpaque, SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPVPC.Text), SUConversiones.ConvierteADouble(txtPVDC.Text), SUConversiones.ConvierteADouble(txtPVPU.Text), SUConversiones.ConvierteADouble(txtPVDU.Text),
                                                  SUConversiones.ConvierteADouble(ddlImpuesto.SelectedIndex), SUConversiones.ConvierteADouble(ddlEstado.SelectedIndex),
                                                  0, lngProveedor, SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text.Trim()), SUConversiones.ConvierteADouble(txtPrcVentaPublico.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPrcVentaDistribuidor.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioMinimoVentaUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPorcentajeMinimo.Text.Trim()))
                    Exit While
                End While
            End If
            'dtrAgro2K.Close()
            dtrAgro2K = Nothing
            If intResp = 7 Then
                'dtrAgro2K.Close()
                'cmdTmp.Connection.Close()
                'cnnAgro2K.Close()
                dtrAgro2K = Nothing
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
            'cmdTmp.Parameters(15).Value = 1

            Try
                'cmdTmp.ExecuteNonQuery()
                dtrAgro2K = Nothing
                dtrAgro2K = RNProduto.IngresaProducto(lngRegistro, txtCodigoProducto.Text.Trim(), txtDescripcion.Text.Trim(),
                                                   lngClase, lngSubClase, lngUnidad, lngEmpaque, SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPVPC.Text), SUConversiones.ConvierteADouble(txtPVDC.Text), SUConversiones.ConvierteADouble(txtPVPU.Text), SUConversiones.ConvierteADouble(txtPVDU.Text),
                                                  SUConversiones.ConvierteADouble(ddlImpuesto.SelectedIndex), SUConversiones.ConvierteADouble(ddlEstado.SelectedIndex),
                                                  1, lngProveedor, SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text.Trim()), SUConversiones.ConvierteADouble(txtPrcVentaPublico.Text.Trim()),
                                                  SUConversiones.ConvierteADouble(txtPrcVentaDistribuidor.Text.Trim()), SUConversiones.ConvierteADouble(txtPrecioMinimoVentaUSD.Text.Trim()), SUConversiones.ConvierteADouble(txtPorcentajeMinimo.Text.Trim()))
                If intResp = 6 Then
                    If txtDescripcion.Text <> strCambios(0) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Descripción", strCambios(0), txtDescripcion.Text)
                    End If
                    If ddlClase.SelectedItem <> strCambios(1) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Clase", strCambios(1), ddlClase.SelectedItem)
                    End If
                    If ddlSubClase.SelectedItem <> strCambios(2) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "SubClase", strCambios(2), ddlSubClase.SelectedItem)
                    End If
                    If ddlUnidad.SelectedItem <> strCambios(3) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Unidad", strCambios(3), ddlUnidad.SelectedItem)
                    End If
                    If ddlEmpaque.SelectedItem <> strCambios(4) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Empaque", strCambios(4), ddlEmpaque.SelectedItem)
                    End If
                    If ddlProveedor.SelectedItem <> strCambios(11) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Proveedor", strCambios(11), ddlProveedor.SelectedItem)
                    End If
                    If txtPVPC.Text <> strCambios(5) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "PVP C$", strCambios(5), txtPVPC.Text)
                    End If
                    If txtPVDC.Text <> strCambios(6) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "PVD C$", strCambios(6), txtPVDC.Text)
                    End If
                    If txtPVPU.Text <> strCambios(7) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "PVP US$", strCambios(7), txtPVPU.Text)
                    End If
                    If txtPVDU.Text <> strCambios(8) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "PVD US$", strCambios(8), txtPVDU.Text)
                    End If
                    If ddlImpuesto.SelectedItem <> strCambios(9) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Impuesto", strCambios(9), ddlImpuesto.SelectedItem)
                    End If
                    If ddlEstado.SelectedItem <> strCambios(10) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Estado", strCambios(10), ddlEstado.SelectedItem)
                    End If
                    If txtPrecioCostoCOR.Text <> strCambios(12) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Precio Costo COR", strCambios(12), txtPrecioCostoCOR.Text)
                    End If
                    If txtPrecioCostoCOR.Text <> strCambios(13) Then
                        Ing_Bitacora(intModulo, txtRegistro.Text, "Precio Costo USD", strCambios(12), txtPrecioCostoUSD.Text)
                    End If
                ElseIf intResp = 0 Then
                    Ing_Bitacora(intModulo, lngRegistro, "Código", "", txtCodigoProducto.Text)
                End If
                MsgBox("Registro Ingresado/Actualizado", MsgBoxStyle.Information, "Aplicación Satisfactoria")
                MoverRegistro("Primero")
            Catch exc As Exception
                MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
            Finally
                'cmdTmp.Connection.Close()
                'cnnAgro2K.Close()
            End Try
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Sub Limpiar()

        Try
            'For intIncr = 1 To txtCollection.Count
            '    txtCollection.Item(intIncr).Text = "0.00"
            'Next
            txtCodigoProducto.Text = String.Empty
            txtCodigoProductoInterno.Text = String.Empty
            '  txtPrecioCostoCOR.Text = "0.00"
            txtDescripcion.Text = ""
            txtRegistro.Text = "0"
            For intIncr = 1 To cboCollection.Count
                cboCollection.Item(intIncr).SelectedIndex = -1
            Next
            For intIncr = 0 To 12
                strCambios(intIncr) = ""
            Next
            txtPorcentajeMinimo.Value = 0
            txtPrecioMinimoVentaUSD.Text = ""
            ddlImpuesto.SelectedIndex = 0
            ddlEstado.SelectedIndex = 0
            txtCodigoProductoInterno.Focus()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub

    Sub Iniciar()
        Dim col As AutoCompleteStringCollection = Nothing
        Try
            'If cnnAgro2K.State = ConnectionState.Open Then
            '    cnnAgro2K.Close()
            'End If
            ''If cmdAgro2K.Connection.State = ConnectionState.Open Then
            ''    cmdAgro2K.Connection.Close()
            ''End If
            'cnnAgro2K.Open()
            'cmdAgro2K.Connection = cnnAgro2K
            'strQuery = ""
            ''strQuery = "Select Registro, Descripcion From prm_Clases"
            'strQuery = "exec ObtieneClases "
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNClase.ObtieneClase()
            col = Nothing
            col = New AutoCompleteStringCollection
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    'ddlClase.Items.Add(dtrAgro2K.GetValue(1))
                    ddlClase.Items.Add(dtrAgro2K.Item("Descripcion"))
                    'ComboBox7.Items.Add(dtrAgro2K.GetValue(0))
                    ComboBox7.Items.Add(dtrAgro2K.Item("registro"))
                    col.Add(dtrAgro2K.Item("Descripcion"))
                    'col.Add(dtrAgro2K.GetValue(1))
                End While
            End If
            dtrAgro2K = Nothing
            'dtrAgro2K.Close()
            ddlClase.DropDownStyle = ComboBoxStyle.DropDown
            'ddlProveedor.AutoCompleteSource = AutoCompleteSource.ListItems
            ddlClase.AutoCompleteSource = AutoCompleteSource.CustomSource
            ddlClase.AutoCompleteCustomSource = col
            ddlClase.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            'strQuery = ""
            'strQuery = "Select Registro, Descripcion From prm_SubClases"
            'strQuery = "exec ObtieneSubClases "
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNSubClase.ObtieneSubClase()
            col = Nothing
            col = New AutoCompleteStringCollection
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    ' ddlSubClase.Items.Add(dtrAgro2K.GetValue(1))
                    ddlSubClase.Items.Add(dtrAgro2K.Item("Descripcion"))
                    'ComboBox8.Items.Add(dtrAgro2K.GetValue(0))
                    ComboBox8.Items.Add(dtrAgro2K.Item("registro"))
                    'col.Add(dtrAgro2K.GetValue(1))
                    col.Add(dtrAgro2K.Item("Descripcion"))
                End While
            End If
            'dtrAgro2K.Close()
            ddlSubClase.DropDownStyle = ComboBoxStyle.DropDown
            'ddlProveedor.AutoCompleteSource = AutoCompleteSource.ListItems
            ddlSubClase.AutoCompleteSource = AutoCompleteSource.CustomSource
            ddlSubClase.AutoCompleteCustomSource = col
            ddlSubClase.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            strQuery = ""
            'strQuery = "Select Registro, Descripcion From prm_Unidades"
            'strQuery = "exec ObtieneUnidades "
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNUnidad.ObtieneUnidad()
            col = Nothing
            col = New AutoCompleteStringCollection
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    ' ddlUnidad.Items.Add(dtrAgro2K.GetValue(1))
                    ddlUnidad.Items.Add(dtrAgro2K.Item("Descripcion"))
                    'ComboBox9.Items.Add(dtrAgro2K.GetValue(0))
                    ComboBox9.Items.Add(dtrAgro2K.Item("registro"))
                    'col.Add(dtrAgro2K.GetValue(1))
                    col.Add(dtrAgro2K.Item("Descripcion"))
                End While
            End If
            'dtrAgro2K.Close()
            ddlUnidad.DropDownStyle = ComboBoxStyle.DropDown
            'ddlProveedor.AutoCompleteSource = AutoCompleteSource.ListItems
            ddlUnidad.AutoCompleteSource = AutoCompleteSource.CustomSource
            ddlUnidad.AutoCompleteCustomSource = col
            ddlUnidad.AutoCompleteMode = AutoCompleteMode.SuggestAppend

            'strQuery = ""
            'strQuery = "Select Registro, Descripcion From prm_Empaques"
            'strQuery = "exec ObtieneEmpaque "
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNEmpaque.ObtieneEmpaque()
            col = Nothing
            col = New AutoCompleteStringCollection
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    'ddlEmpaque.Items.Add(dtrAgro2K.GetValue(1))
                    ddlEmpaque.Items.Add(dtrAgro2K.Item("Descripcion"))
                    'ComboBox10.Items.Add(dtrAgro2K.GetValue(0))
                    ComboBox10.Items.Add(dtrAgro2K.Item("Registro"))
                    'col.Add(dtrAgro2K.GetValue(1))
                    col.Add(dtrAgro2K.Item("Descripcion"))
                End While
            End If
            'dtrAgro2K.Close()
            ddlEmpaque.DropDownStyle = ComboBoxStyle.DropDown
            'ddlProveedor.AutoCompleteSource = AutoCompleteSource.ListItems
            ddlEmpaque.AutoCompleteSource = AutoCompleteSource.CustomSource
            ddlEmpaque.AutoCompleteCustomSource = col
            ddlEmpaque.AutoCompleteMode = AutoCompleteMode.SuggestAppend

            'strQuery = ""
            'strQuery = "Select Registro, Nombre From prm_Proveedores"
            'strQuery = "exec ObtieneProveedoresProducto "
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNProveedor.ObtieneProveedoresProducto()
            col = Nothing
            col = New AutoCompleteStringCollection
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    ' ddlProveedor.Items.Add(dtrAgro2K.GetValue(1))
                    ddlProveedor.Items.Add(dtrAgro2K.Item("Nombre"))
                    'ComboBox12.Items.Add(dtrAgro2K.GetValue(0))
                    ComboBox12.Items.Add(dtrAgro2K.Item("registro"))
                    'col.Add(dtrAgro2K.GetValue(1))
                    col.Add(dtrAgro2K.Item("Nombre"))
                End While

            End If
            'dtrAgro2K.Close()
            'cmdAgro2K.Connection.Close()
            'cnnAgro2K.Close()
            ddlProveedor.DropDownStyle = ComboBoxStyle.DropDown
            'ddlProveedor.AutoCompleteSource = AutoCompleteSource.ListItems
            ddlProveedor.AutoCompleteSource = AutoCompleteSource.CustomSource
            ddlProveedor.AutoCompleteCustomSource = col
            ddlProveedor.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub

    Sub MoverRegistroCodigoInterno(ByVal StrDato As String)
        Try
            strQuery = String.Empty
            strQuery = "Select registro from prm_Productos Where registro = " & SUConversiones.ConvierteALong(txtCodigoProductoInterno.Text)
            strCodigoInternoTmp = String.Empty
            strCodigoInternoTmp = txtCodigoProductoInterno.Text

            Limpiar()
            UbicarRegistroCodigoInterno(StrDato)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub


    Sub MoverRegistro(ByVal StrDato As String)
        Try
            Select Case StrDato
                Case "Primero"
                    strQuery = "Select top 1 Codigo from prm_Productos order by registro asc"
                Case "Anterior"
                    strQuery = "Select Max(Codigo) from prm_Productos Where codigo < '" & txtCodigoProducto.Text & "'"
                Case "Siguiente"
                    strQuery = "Select Min(Codigo) from prm_Productos Where codigo > '" & txtCodigoProducto.Text & "'"
                Case "Ultimo"
                    strQuery = "Select top 1 Codigo from prm_Productos order by registro desc"
                Case "Igual"
                    strQuery = "Select Codigo from prm_Productos Where codigo = '" & txtCodigoProducto.Text & "'"
                    strCodigoTmp = ""
                    strCodigoTmp = txtCodigoProducto.Text
            End Select
            Limpiar()
            UbicarRegistro(StrDato)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub

    Sub UbicarRegistroCodigoInterno(ByVal StrDato As String)

        Dim strCodigo As String = String.Empty
        Dim lngClase As Long = 0
        Dim lngSubClase As Long = 0
        Dim lngUnidad As Long = 0
        Dim lngEmpaque As Long = 0
        Dim lngProveedor As Long = 0
        Dim objParametroEmpresa As SEParametroEmpresa = Nothing
        Try
            objParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()
            'If cnnAgro2K.State = ConnectionState.Open Then
            '    cnnAgro2K.Close()
            'End If
            'If cmdAgro2K.Connection IsNot Nothing Then
            '    If cmdAgro2K.Connection.State = ConnectionState.Open Then
            '        cmdAgro2K.Connection.Close()
            '    End If
            'End If
            SUFunciones.CierraConexionBD(cnnAgro2K)
            SUFunciones.CierraComando(cmdAgro2K)
            SUFunciones.CierraConexioDR(dtrAgro2K)
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            strCodigo = ""
            While dtrAgro2K.Read
                If IsDBNull(dtrAgro2K.Item("registro")) = False Then
                    strCodigo = dtrAgro2K.Item("registro")
                End If
            End While
            SUFunciones.CierraConexioDR(dtrAgro2K)
            'If strCodigo = "" Then
            If strCodigo.Equals(String.Empty) Then
                If StrDato = "Igual" Then
                    txtCodigoProductoInterno.Text = strCodigoInternoTmp
                    MsgBox("No existe un registro con ese código en la tabla", MsgBoxStyle.Information, "Extracción de Registro")
                Else
                    MsgBox("Este es el primer/ultimo registro de la tabla", MsgBoxStyle.Exclamation, "Extracción de Registro")
                End If
                SUFunciones.CierraConexionBD(cnnAgro2K)
                SUFunciones.CierraComando(cmdAgro2K)
                Exit Sub
            End If
            strQuery = ""
            strQuery = "Select * From prm_Productos Where registro = '" & strCodigo & "'"
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            lngClase = 0
            lngSubClase = 0
            lngUnidad = 0
            lngEmpaque = 0
            lngProveedor = 0
            While dtrAgro2K.Read
                txtRegistro.Text = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                txtCodigoProducto.Text = dtrAgro2K.Item("Codigo")
                txtCodigoProductoInterno.Text = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                'txtDescripcion.Text = dtrAgro2K.GetValue(2)
                txtDescripcion.Text = dtrAgro2K.Item("descripcion")
                'lngClase = dtrAgro2K.GetValue(3)
                lngClase = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regclase"))
                'lngSubClase = dtrAgro2K.GetValue(4)
                lngSubClase = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regsubclase"))
                'lngUnidad = dtrAgro2K.GetValue(5)
                lngUnidad = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regunidad"))
                'lngEmpaque = dtrAgro2K.GetValue(6)
                lngEmpaque = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regempaque"))
                'lngProveedor = dtrAgro2K.GetValue(7)
                lngProveedor = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regproveedor"))
                'txtPrecioCostoUSD.Text = dtrAgro2K.GetValue(8)
                txtPrecioCostoUSD.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioCostoUSD"))
                'txtPrecioCostoCOR.Text = dtrAgro2K.GetValue(9)
                txtPrecioCostoCOR.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioCostoCOR"))
                'txtPVPC.Text = dtrAgro2K.GetValue(10)
                txtPVPC.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvpc"))
                'txtPVDC.Text = dtrAgro2K.GetValue(11)
                txtPVDC.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvdc"))
                'txtPVPU.Text = dtrAgro2K.GetValue(12)
                txtPVPU.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvpu"))
                'txtPVDU.Text = dtrAgro2K.GetValue(13)
                txtPVDU.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvdu"))

                txtPorcentajeMinimo.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioMinimoVenta"))
                If SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioMinimoVenta")) = 0 Then
                    txtPorcentajeMinimo.Text = Math.Round((objParametroEmpresa.PorcMinimoVenta * 100), 2)
                End If
                'ddlImpuesto.SelectedIndex = dtrAgro2K.GetValue(14)
                ddlImpuesto.SelectedIndex = SUConversiones.ConvierteAInt(dtrAgro2K.Item("impuesto"))
                'ddlEstado.SelectedIndex = dtrAgro2K.GetValue(15)
                ddlEstado.SelectedIndex = SUConversiones.ConvierteAInt(dtrAgro2K.Item("estado"))

                txtPrecioMinimoVenta.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioMinimoVenta"))
                txtPrecioMinimoVentaUSD.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioMinimoVentaUSD"))
                txtPrcVentaDistribuidor.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioVentaDistribuidor"))
                txtPrcVentaPublico.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioVentaPublico"))

                'strCambios(0) = dtrAgro2K.GetValue(2)
                strCambios(0) = dtrAgro2K.Item("descripcion")
                'strCambios(5) = dtrAgro2K.GetValue(10)
                strCambios(5) = dtrAgro2K.Item("pvpc")
                'strCambios(6) = dtrAgro2K.GetValue(11)
                strCambios(6) = dtrAgro2K.Item("pvdc")
                'strCambios(7) = dtrAgro2K.GetValue(12)
                strCambios(7) = dtrAgro2K.Item("pvpu")
                'strCambios(8) = dtrAgro2K.GetValue(13)
                strCambios(8) = dtrAgro2K.Item("pvdu")
                strCambios(9) = ddlImpuesto.SelectedItem
                strCambios(10) = ddlEstado.SelectedItem
                strCambios(11) = ddlProveedor.SelectedItem
                'strCambios(12) = dtrAgro2K.GetValue(8)
                strCambios(12) = dtrAgro2K.Item("PrecioCostoUSD")
                'strCambios(13) = dtrAgro2K.GetValue(9)
                strCambios(13) = dtrAgro2K.Item("PrecioCostoCOR")

            End While
            ComboBox7.SelectedIndex = -1
            For intIncr = 0 To ComboBox7.Items.Count - 1
                ComboBox7.SelectedIndex = intIncr
                If ComboBox7.SelectedItem = lngClase Then
                    ddlClase.SelectedIndex = ComboBox7.SelectedIndex
                    strCambios(1) = ddlClase.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox8.SelectedIndex = -1
            For intIncr = 0 To ComboBox8.Items.Count - 1
                ComboBox8.SelectedIndex = intIncr
                If ComboBox8.SelectedItem = lngSubClase Then
                    ddlSubClase.SelectedIndex = ComboBox8.SelectedIndex
                    strCambios(2) = ddlSubClase.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox9.SelectedIndex = -1
            For intIncr = 0 To ComboBox9.Items.Count - 1
                ComboBox9.SelectedIndex = intIncr
                If ComboBox9.SelectedItem = lngUnidad Then
                    ddlUnidad.SelectedIndex = ComboBox9.SelectedIndex
                    strCambios(3) = ddlUnidad.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox10.SelectedIndex = -1
            For intIncr = 0 To ComboBox10.Items.Count - 1
                ComboBox10.SelectedIndex = intIncr
                If ComboBox10.SelectedItem = lngEmpaque Then
                    ddlEmpaque.SelectedIndex = ComboBox10.SelectedIndex
                    strCambios(4) = ddlEmpaque.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox12.SelectedIndex = -1
            For intIncr = 0 To ComboBox12.Items.Count - 1
                ComboBox12.SelectedIndex = intIncr
                If ComboBox12.SelectedItem = lngProveedor Then
                    ddlProveedor.SelectedIndex = ComboBox12.SelectedIndex
                    strCambios(11) = ddlProveedor.SelectedItem
                    Exit For
                End If
            Next intIncr
            SUFunciones.CierraConexionBD(cnnAgro2K)
            SUFunciones.CierraComando(cmdAgro2K)
            SUFunciones.CierraConexioDR(dtrAgro2K)
            'dtrAgro2K.Close()
            'cmdAgro2K.Connection.Close()
            'cnnAgro2K.Close()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub

    Sub UbicarRegistro(ByVal StrDato As String)

        Dim strCodigo As String = String.Empty
        Dim lngClase As Long = 0
        Dim lngSubClase As Long = 0
        Dim lngUnidad As Long = 0
        Dim lngEmpaque As Long = 0
        Dim lngProveedor As Long = 0
        Dim objParametroEmpresa As SEParametroEmpresa = Nothing
        Try
            objParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()
            'If cnnAgro2K.State = ConnectionState.Open Then
            '    cnnAgro2K.Close()
            'End If
            'If cmdAgro2K.Connection IsNot Nothing Then
            '    If cmdAgro2K.Connection.State = ConnectionState.Open Then
            '        cmdAgro2K.Connection.Close()
            '    End If
            'End If
            SUFunciones.CierraConexionBD(cnnAgro2K)
            SUFunciones.CierraComando(cmdAgro2K)
            SUFunciones.CierraConexioDR(dtrAgro2K)
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            strCodigo = String.Empty
            If dtrAgro2K Is Nothing Then
                MsgBox("No existe un registro con ese código en la tabla", MsgBoxStyle.Information, "Extracción de Registro")
                sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
                objError.Clase = sNombreClase
                objError.Metodo = sNombreMetodo
                objError.descripcion = "Registro no encontrado"
                SULogs.EscribeLog(objError.Clase, sNombreMetodo, strQuery, "No existe un registro con ese código en la tabla", EventLogEntryType.Error)
                SNError.IngresaError(objError)
                Me.Cursor = Cursors.Default

                Exit Sub
            End If
            While dtrAgro2K.Read
                If IsDBNull(dtrAgro2K.GetValue(0)) = False Then
                    strCodigo = dtrAgro2K.GetValue(0)
                End If
            End While
            dtrAgro2K.Close()
            If strCodigo = "" Then
                If StrDato = "Igual" Then
                    txtCodigoProducto.Text = strCodigoTmp
                    MsgBox("No existe un registro con ese código en la tabla", MsgBoxStyle.Information, "Extracción de Registro")
                Else
                    MsgBox("Este es el primer/ultimo registro de la tabla", MsgBoxStyle.Exclamation, "Extracción de Registro")
                End If
                SUFunciones.CierraConexionBD(cnnAgro2K)
                SUFunciones.CierraComando(cmdAgro2K)
                SUFunciones.CierraConexioDR(dtrAgro2K)
                'cmdAgro2K.Connection.Close()
                'cnnAgro2K.Close()
                'Exit Sub
            End If
            'strQuery = String.Empty
            'strQuery = "Select * From prm_Productos Where Codigo = '" & strCodigo & "'"
            'cmdAgro2K.CommandText = strQuery
            'dtrAgro2K = cmdAgro2K.ExecuteReader
            dtrAgro2K = Nothing
            dtrAgro2K = RNProduto.UbicarProductoParaProducto(strCodigo)
            lngClase = 0
            lngSubClase = 0
            lngUnidad = 0
            lngEmpaque = 0
            lngProveedor = 0
            If dtrAgro2K Is Nothing Then
                MsgBox("No existe un registro con ese código en la tabla", MsgBoxStyle.Information, "Extracción de Registro")
                sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
                objError.Clase = sNombreClase
                objError.Metodo = sNombreMetodo
                objError.descripcion = "Registro no encontrado"
                SULogs.EscribeLog(objError.Clase, sNombreMetodo, strQuery, "Registro no encontrado", EventLogEntryType.Error)
                SNError.IngresaError(objError)
                Me.Cursor = Cursors.Default

                Exit Sub
            End If
            While dtrAgro2K.Read
                txtRegistro.Text = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                txtCodigoProducto.Text = dtrAgro2K.Item("Codigo")
                txtCodigoProductoInterno.Text = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                'txtDescripcion.Text = dtrAgro2K.GetValue(2)
                txtDescripcion.Text = dtrAgro2K.Item("descripcion")
                'lngClase = dtrAgro2K.GetValue(3)
                lngClase = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regclase"))
                'lngSubClase = dtrAgro2K.GetValue(4)
                lngSubClase = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regsubclase"))
                'lngUnidad = dtrAgro2K.GetValue(5)
                lngUnidad = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regunidad"))
                'lngEmpaque = dtrAgro2K.GetValue(6)
                lngEmpaque = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regempaque"))
                'lngProveedor = dtrAgro2K.GetValue(7)
                lngProveedor = SUConversiones.ConvierteAInt(dtrAgro2K.Item("regproveedor"))
                'txtPrecioCostoUSD.Text = dtrAgro2K.GetValue(8)
                txtPrecioCostoUSD.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioCostoUSD"))
                'txtPrecioCostoCOR.Text = dtrAgro2K.GetValue(9)
                txtPrecioCostoCOR.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioCostoCOR"))
                'txtPVPC.Text = dtrAgro2K.GetValue(10)
                txtPVPC.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvpc"))
                'txtPVDC.Text = dtrAgro2K.GetValue(11)
                txtPVDC.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvdc"))
                'txtPVPU.Text = dtrAgro2K.GetValue(12)
                txtPVPU.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvpu"))
                'txtPVDU.Text = dtrAgro2K.GetValue(13)
                txtPVDU.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("pvdu"))
                'ddlImpuesto.SelectedIndex = dtrAgro2K.GetValue(14)
                ddlImpuesto.SelectedIndex = SUConversiones.ConvierteAInt(dtrAgro2K.Item("impuesto"))
                'ddlEstado.SelectedIndex = dtrAgro2K.GetValue(15)
                ddlEstado.SelectedIndex = SUConversiones.ConvierteAInt(dtrAgro2K.Item("estado"))
                txtPrecioMinimoVenta.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioMinimoVenta"))
                txtPrecioMinimoVentaUSD.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrecioMinimoVentaUSD"))
                txtPrcVentaDistribuidor.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioVentaDistribuidor"))
                txtPrcVentaPublico.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioVentaPublico"))

                txtPorcentajeMinimo.Text = SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioMinimoVenta"))
                If SUConversiones.ConvierteADouble(dtrAgro2K.Item("PrcPrecioMinimoVenta")) = 0 Then
                    txtPorcentajeMinimo.Text = Math.Round((objParametroEmpresa.PorcMinimoVenta * 100), 2)
                End If

                'strCambios(0) = dtrAgro2K.GetValue(2)
                strCambios(0) = dtrAgro2K.Item("descripcion")
                'strCambios(5) = dtrAgro2K.GetValue(10)
                strCambios(5) = dtrAgro2K.Item("pvpc")
                'strCambios(6) = dtrAgro2K.GetValue(11)
                strCambios(6) = dtrAgro2K.Item("pvdc")
                'strCambios(7) = dtrAgro2K.GetValue(12)
                strCambios(7) = dtrAgro2K.Item("pvpu")
                'strCambios(8) = dtrAgro2K.GetValue(13)
                strCambios(8) = dtrAgro2K.Item("pvdu")
                strCambios(9) = ddlImpuesto.SelectedItem
                strCambios(10) = ddlEstado.SelectedItem
                strCambios(11) = ddlProveedor.SelectedItem
                'strCambios(12) = dtrAgro2K.GetValue(8)
                strCambios(12) = dtrAgro2K.Item("PrecioCostoUSD")
                'strCambios(13) = dtrAgro2K.GetValue(9)
                strCambios(13) = dtrAgro2K.Item("PrecioCostoCOR")

            End While
            dtrAgro2K = Nothing
            ComboBox7.SelectedIndex = -1
            For intIncr = 0 To ComboBox7.Items.Count - 1
                ComboBox7.SelectedIndex = intIncr
                If ComboBox7.SelectedItem = lngClase Then
                    ddlClase.SelectedIndex = ComboBox7.SelectedIndex
                    strCambios(1) = ddlClase.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox8.SelectedIndex = -1
            For intIncr = 0 To ComboBox8.Items.Count - 1
                ComboBox8.SelectedIndex = intIncr
                If ComboBox8.SelectedItem = lngSubClase Then
                    ddlSubClase.SelectedIndex = ComboBox8.SelectedIndex
                    strCambios(2) = ddlSubClase.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox9.SelectedIndex = -1
            For intIncr = 0 To ComboBox9.Items.Count - 1
                ComboBox9.SelectedIndex = intIncr
                If ComboBox9.SelectedItem = lngUnidad Then
                    ddlUnidad.SelectedIndex = ComboBox9.SelectedIndex
                    strCambios(3) = ddlUnidad.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox10.SelectedIndex = -1
            For intIncr = 0 To ComboBox10.Items.Count - 1
                ComboBox10.SelectedIndex = intIncr
                If ComboBox10.SelectedItem = lngEmpaque Then
                    ddlEmpaque.SelectedIndex = ComboBox10.SelectedIndex
                    strCambios(4) = ddlEmpaque.SelectedItem
                    Exit For
                End If
            Next intIncr
            ComboBox12.SelectedIndex = -1
            For intIncr = 0 To ComboBox12.Items.Count - 1
                ComboBox12.SelectedIndex = intIncr
                If ComboBox12.SelectedItem = lngProveedor Then
                    ddlProveedor.SelectedIndex = ComboBox12.SelectedIndex
                    strCambios(11) = ddlProveedor.SelectedItem
                    Exit For
                End If
            Next intIncr
            SUFunciones.CierraConexionBD(cnnAgro2K)
            SUFunciones.CierraComando(cmdAgro2K)
            SUFunciones.CierraConexioDR(dtrAgro2K)
            'dtrAgro2K.Close()
            'cmdAgro2K.Connection.Close()
            'cnnAgro2K.Close()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
        End Try
    End Sub


    Private Sub cntmenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            MoverRegistro(sender.text)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
            Exit Sub
        End Try


    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCodigoProducto.GotFocus, txtDescripcion.GotFocus, txtPrecioCostoCOR.GotFocus, txtPrecioCostoUSD.GotFocus, txtPVPC.GotFocus, txtPVDC.GotFocus, txtPVPU.GotFocus, txtPVDU.GotFocus, ddlClase.GotFocus, ddlSubClase.GotFocus, ddlUnidad.GotFocus, ddlEmpaque.GotFocus, ddlImpuesto.GotFocus, ddlEstado.GotFocus, txtPrecioCostoCOR.GotFocus, txtCodigoProductoInterno.GotFocus
        Dim strCampo As String = String.Empty
        Try
            CalculaCostosYPreciosVentas(sender.name.ToString)
            Label14.Visible = False
            Select Case sender.name.ToString
                Case "txtCodigoProducto" : strCampo = "Código" : Label14.Visible = True
                Case "txtCodigoProductoInterno" : strCampo = "Código Interno del sistema" : Label14.Visible = True
                Case "txtDescripcion" : strCampo = "Descripción"
                Case "txtPVPC" : strCampo = "PVP C$"
                Case "txtPVDC" : strCampo = "PVD C$"
                Case "txtPVPU" : strCampo = "PVP U$"
                Case "txtPVDU" : strCampo = "PVD U$"
                Case "txtCostoCOR" : strCampo = "Precio Costo C$"
                Case "txtCostoUSD" : strCampo = "Precio Costo U$"
                Case "ddlClase" : strCampo = "Clase"
                Case "ddlSubClase" : strCampo = "SubClase"
                Case "ddlUnidad" : strCampo = "Unidad"
                Case "ddlEmpaque" : strCampo = "Empaque"
                Case "ddlImpuesto" : strCampo = "Impuesto"
                Case "ddlEstado" : strCampo = "Estado"
            End Select
            sender.selectall()
            'StatusBar1.Panels.Item(0).Text = strCampo
            UltraStatusBar1.Panels.Item(0).Text = strCampo
            'StatusBar1.Panels.Item(1).Text = sender.tag
            UltraStatusBar1.Panels.Item(1).Text = sender.tag
            ObtengoDatosListadoAyuda()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
            Exit Sub
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            If blnUbicar = True Then
                blnUbicar = False
                Timer1.Enabled = False
                If strUbicar <> "" Then
                    txtCodigoProducto.Text = strUbicar
                    MoverRegistro("Igual")
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Timer1.Stop()
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
            Exit Sub
        End Try
    End Sub

    Private Sub CalculaCostosYPreciosVentas(ByVal psCampo As String)
        Dim objParametroEmpresa As SEParametroEmpresa = Nothing
        Dim lnPrcMinimoVenta As Double = 0
        Dim lnMontoMinimoVenta As Double = 0
        Dim lnTasaVentaPublico As Double = 0
        Dim lnTasaVentaDistribuidor As Double = 0
        Dim lnTasaCambioGlobal As Double = 0
        Dim lnMontoMinimoVentaUSD As Double = 0
        Try
            lnTasaCambioGlobal = RNParametroEmpresa.ObtieneTasaCambioGlobal()
            objParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()
            lnTasaVentaDistribuidor = Math.Round((SUConversiones.ConvierteADouble(txtPrcVentaDistribuidor.Text.Trim()) / 100), 2)
            lnTasaVentaPublico = Math.Round((SUConversiones.ConvierteADouble(txtPrcVentaPublico.Text.Trim()) / 100), 2)

            If objParametroEmpresa IsNot Nothing Then
                lnPrcMinimoVenta = objParametroEmpresa.PorcMinimoVenta
            End If
            If lnPrcMinimoVenta = 0 Then
                MsgBox("No se ha podido obtener el Porcentaje Minimo de Venta ", MsgBoxStyle.Critical, "Productos")
                Exit Sub
            End If

            If SUConversiones.ConvierteADouble(txtPorcentajeMinimo.Value) = 0 Then
                txtPorcentajeMinimo.Value = Math.Round((lnPrcMinimoVenta * 100), 2)
            End If
            'If psCampo.Equals("txtPrecioCostoUSD") AndAlso SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()) > 0 Then
            '    txtPrecioCostoCOR.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()) * lnTasaCambioGlobal)), 2), "#,##0.#0")
            '    ' txtPVPU.Text = Format((lnTasaVentaPublico * SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim())) + SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()), "#,##0.#0")
            'End If
            If SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) > 0 Then
                txtPrecioCostoUSD.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) / lnTasaCambioGlobal)), 2), "#,##0.#0")
            End If
            'If psCampo.Equals("txtPVDU") AndAlso SUConversiones.ConvierteADouble(txtPVDU.Text.Trim()) > 0 Then
            '    txtPVDC.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVDU.Text.Trim()) * lnTasaCambioGlobal)), 2), "#,##0.#0")
            'End If
            If SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) > 0 Then
                txtPVDU.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) / lnTasaCambioGlobal)), 2), "#,##0.#0")
            End If
            'If psCampo.Equals("txtPVPU") AndAlso SUConversiones.ConvierteADouble(txtPVPU.Text.Trim()) > 0 Then
            '    txtPVPC.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVPU.Text.Trim()) * lnTasaCambioGlobal)), 2), "#,##0.#0")
            'End If
            If SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) > 0 Then
                txtPVPU.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) / lnTasaCambioGlobal)), 2), "#,##0.#0")
            End If

            'txtPrcVentaPublico.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVPU.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()) * 100), 2), "#,##0.#0")
            'txtPrcVentaDistribuidor.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVDU.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoUSD.Text.Trim()) * 100), 2), "#,##0.#0")

            txtPrcVentaPublico.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) * 100), 2), "#,##0.#0")
            txtPrcVentaDistribuidor.Text = Format(Math.Round(((SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) * 100), 2), "#,##0.#0")


            lnMontoMinimoVentaUSD = 0
            lnMontoMinimoVentaUSD = SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text) * Math.Round((SUConversiones.ConvierteADouble(txtPorcentajeMinimo.Value) / 100), 2)
            txtPrecioMinimoVenta.Text = Format(lnMontoMinimoVentaUSD + SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text), "#,##0.#0")

            'lnMontoMinimoVenta = SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text) * lnPrcMinimoVenta
            'txtPrecioMinimoVenta.Text = Format(lnMontoMinimoVenta + SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text), "#,##0.#0")
            txtPrecioMinimoVentaUSD.Text = Format(Math.Round((SUConversiones.ConvierteADouble(txtPrecioMinimoVenta.Text) / lnTasaCambioGlobal), 2), "#,##0.#0")
            txtPVDU.Text = Format(Math.Round((SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) / lnTasaCambioGlobal), 2), "#,##0.#0")
            txtPVPU.Text = Format(Math.Round((SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) / lnTasaCambioGlobal), 2), "#,##0.#0")

            'If psCampo.Equals("txtPVDC") AndAlso SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) > 0 Then
            If SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) > 0 Then
                txtPrcVentaDistribuidor.Text = Math.Round(((SUConversiones.ConvierteADouble(txtPVDC.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) * 100), 2)
            End If
            ' If psCampo.Equals("txtPVPC") AndAlso SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) > 0 Then
            If SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) > 0 Then
                txtPrcVentaPublico.Text = Math.Round(((SUConversiones.ConvierteADouble(txtPVPC.Text.Trim()) - SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) / SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim()) * 100), 2)
            End If
            'If psCampo.Equals("txtPrcVentaDistribuidor") AndAlso SUConversiones.ConvierteADouble(txtPrcVentaDistribuidor.Text.Trim()) > 0 Then
            '    txtPVDC.Text = (lnTasaVentaDistribuidor * SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) + SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())
            'End If
            'If psCampo.Equals("txtPrcVentaPublico") AndAlso SUConversiones.ConvierteADouble(txtPrcVentaPublico.Text.Trim()) > 0 Then
            '    txtPVPC.Text = (lnTasaVentaPublico * SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())) + SUConversiones.ConvierteADouble(txtPrecioCostoCOR.Text.Trim())
            'End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Timer1.Stop()
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Importar Recibos")
            'Exit Sub
        End Try
    End Sub
    Private Sub ComboBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPorcentajeMinimo.KeyDown, txtCodigoProducto.KeyDown, txtDescripcion.KeyDown, txtPrecioCostoCOR.KeyDown, txtPrecioCostoUSD.KeyDown, txtPVPC.KeyDown, txtPVDC.KeyDown, txtPVPU.KeyDown, txtPVDU.KeyDown, ddlClase.KeyDown, ddlSubClase.KeyDown, ddlUnidad.KeyDown, ddlEmpaque.KeyDown, ddlImpuesto.KeyDown, ddlEstado.KeyDown, ddlProveedor.KeyDown, txtPrecioCostoCOR.KeyDown, txtCodigoProductoInterno.KeyDown, txtPrecioCostoCOR.KeyDown, txtPVPC.KeyDown, txtPVDC.KeyDown, txtPrecioCostoUSD.KeyDown, txtPrecioMinimoVenta.KeyDown, txtPrecioMinimoVentaUSD.KeyDown, txtPrcVentaPublico.KeyDown, txtPrcVentaDistribuidor.KeyDown

        Try
            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                CalculaCostosYPreciosVentas(sender.name.ToString)
            End If
            If e.KeyCode = Keys.Enter Then

                'Select Case sender.name.ToString
                '    Case "txtCodigoProductoInterno" : MoverRegistroCodigoInterno("Igual") : txtCodigoProducto.Focus()
                '    Case "txtCodigoProducto" : MoverRegistro("Igual") : txtDescripcion.Focus()
                '    Case "txtDescripcion" : ddlClase.Focus()
                '    Case "ddlClase" : ddlSubClase.Focus()
                '    Case "ddlSubClase" : ddlUnidad.Focus()
                '    Case "ddlUnidad" : ddlEmpaque.Focus()
                '    Case "ddlEmpaque" : ddlProveedor.Focus()
                '    Case "ddlProveedor" : txtPrecioCostoCOR.Focus()
                '    Case "txtPrecioCostoCOR" : txtPrecioCostoUSD.Focus()
                '    Case "txtPrecioCostoUSD" : txtPVPC.Focus()
                '    Case "txtPVPC" : txtPrcVentaPublico.Focus()
                '    'Case "ddlImpuesto" : txtPVPC.Focus()
                '    Case "txtPrcVentaPublico" : txtPVDC.Focus()
                '   ' Case "txtPrecioMinimoVenta" : txtPrcVentaPublico.Focus()
                '    Case "txtPVDC" : txtPrcVentaDistribuidor.Focus()
                '    Case "txtPrcVentaDistribuidor" : ddlImpuesto.Focus()
                '    Case "ddlImpuesto" : ddlEstado.Focus()
                '    Case "ddlEstado" : txtCodigoProductoInterno.Focus()
                '        'Case "txtPVPC" : txtPVDC.Focus()
                '        'Case "txtPVDC" : ddlEstado.Focus()
                '        'Case "txtPVPU" : txtPVDU.Focus()
                '        'Case "txtPVDU" : ddlEstado.Focus()
                'End Select
                Select Case sender.name.ToString
                    Case "txtCodigoProductoInterno" : MoverRegistroCodigoInterno("Igual") : txtCodigoProducto.Focus()
                    Case "txtCodigoProducto" : MoverRegistro("Igual") : txtDescripcion.Focus()
                    Case "txtDescripcion" : ddlClase.Focus()
                    Case "ddlClase" : ddlSubClase.Focus()
                    Case "ddlSubClase" : ddlUnidad.Focus()
                    Case "ddlUnidad" : ddlEmpaque.Focus()
                    Case "ddlEmpaque" : ddlProveedor.Focus()
                    Case "ddlProveedor" : txtPrecioCostoCOR.Focus()
                    'Case "txtPrecioCostoUSD" : ddlImpuesto.Focus()
                    Case "txtPrecioCostoCOR" : txtPorcentajeMinimo.Focus()

                    Case "txtPorcentajeMinimo" : txtPVPC.Focus()
                    'Case "ddlImpuesto" : txtPVPC.Focus()
                    'Case "txtPrcVentaPublico" : txtPVDC.Focus()
                   ' Case "txtPrecioMinimoVentaUSD" : txtPrcVentaPublico.Focus()
                    Case "txtPVPC" : txtPVDC.Focus()
                    Case "txtPVDC" : ddlImpuesto.Focus()
                    'Case "txtPrcVentaDistribuidor" : ddlImpuesto.Focus()
                    Case "ddlImpuesto" : ddlEstado.Focus()
                    Case "ddlEstado" : txtCodigoProducto.Focus()
                        'Case "txtPVPC" : txtPVDC.Focus()
                        'Case "txtPVDC" : ddlEstado.Focus()
                        'Case "txtPVPU" : txtPVDU.Focus()
                        'Case "txtPVDU" : ddlEstado.Focus()
                End Select

            End If

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
        End Try

    End Sub

    Private Sub TextBox3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPrecioCostoUSD.LostFocus, txtPrecioCostoCOR.LostFocus, txtPVPC.LostFocus, txtPVDC.LostFocus, txtPVPU.LostFocus, txtPVDU.LostFocus
        Try
            If IsNumeric(sender.text) = True Then
                sender.text = Format(SUConversiones.ConvierteADouble(sender.text), "#,##0.#0")
            Else
                MsgBox("Tiene que ser un valor numético válido. Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                sender.focus()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Productos")
        End Try
    End Sub


    Private Sub txtMaximoDescuento_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)

    End Sub

    'Private Sub MenuItem16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem16.Click
    '    Select Case sender.text.ToString
    '        Case "Listado de Precios Costo"
    '            Dim frmNew As New actrptViewer
    '            intRptFactura = 30
    '            intModulo = 43
    '            strQuery = "exec sp_Reportes " & intModulo & " "
    '            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
    '            frmNew.Show()
    '    End Select

    'End Sub

    'Private Sub MenuItem17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem17.Click
    '    Select Case sender.text.ToString
    '        Case "Listado de precios de Venta Minorista"
    '            Dim frmNew As New actrptViewer
    '            intRptFactura = 30
    '            intModulo = 44
    '            strQuery = "exec sp_Reportes " & intModulo & " "
    '            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
    '            frmNew.Show()
    '    End Select
    'End Sub

    'Private Sub MenuItem18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem18.Click
    '    Select Case sender.text.ToString
    '        Case "Listado de precios de Venta Mayorista"
    '            Dim frmNew As New actrptViewer
    '            intRptFactura = 30
    '            intModulo = 45
    '            strQuery = "exec sp_Reportes " & intModulo & " "
    '            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
    '            frmNew.Show()
    '    End Select
    'End Sub

    Private Sub ButtonItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnListado.Click

    End Sub

    Private Sub btnListadoProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnListadoProducto.Click
        Try
            intModulo = 11
            Dim frmNew As New actrptViewer
            intRptFactura = 30
            strQuery = "exec sp_Reportes " & intModulo & " "
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub btnPrecioCosto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrecioCosto.Click
        Try
            Dim frmNew As New actrptViewer
            intRptFactura = 30
            intModulo = 43
            strQuery = "exec sp_Reportes " & intModulo & " "
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try
    End Sub

    Private Sub btnlstPrecioMinorista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnlstPrecioMinorista.Click
        Try
            Dim frmNew As New actrptViewer
            intRptFactura = 30
            intModulo = 44
            strQuery = "exec sp_Reportes " & intModulo & " "
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try
    End Sub

    Private Sub btnLstVentaMayorista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLstVentaMayorista.Click
        Try
            Dim frmNew As New actrptViewer
            intRptFactura = 30
            intModulo = 45
            strQuery = "exec sp_Reportes " & intModulo & " "
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try
    End Sub

    Private Sub btnPrimerRegistro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrimerRegistro.Click
        Try
            MoverRegistro("Primero")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub btnAnteriorRegistro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnteriorRegistro.Click
        Try
            MoverRegistro("Anterior")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub btnSiguienteRegistro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSiguienteRegistro.Click
        Try
            MoverRegistro("Siguiente")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub btnUltimoRegistro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUltimoRegistro.Click
        Try
            MoverRegistro("Ultimo")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub btnIgual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIgual.Click
        Try
            MoverRegistro("Igual")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
        End Try

    End Sub

    Private Sub cmdiSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub

    Private Sub cmdiLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiLimpiar.Click
        Try
            Limpiar()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
            Exit Sub
        End Try

    End Sub

    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        Try
            Guardar()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
            Exit Sub
        End Try

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub ddlClase_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlClase.SelectedIndexChanged

    End Sub

    Private Sub ddlUnidad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlUnidad.SelectedIndexChanged

    End Sub

    Private Sub Label15_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub prcGananciPublico_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub lblPrecioCostoCOR_Click(sender As Object, e As EventArgs) Handles lblPrecioCostoCOR.Click

    End Sub



    Private Sub Label15_Click_1(sender As Object, e As EventArgs) Handles Label15.Click

    End Sub

    Private Sub txtPrecioCostoCOR_EditValueChanged(sender As Object, e As EventArgs) Handles txtPrecioCostoCOR.EditValueChanged

    End Sub

    Private Sub txtPVDC_TextChanged(sender As Object, e As EventArgs) Handles txtPVDC1.TextChanged

    End Sub

    Private Sub txtPrecioCostoUSD_EditValueChanged(sender As Object, e As EventArgs) Handles txtPrecioCostoUSD.EditValueChanged

    End Sub

    Private Sub SpinEdit1_EditValueChanged(sender As Object, e As EventArgs) Handles txtPrcVentaPublico.EditValueChanged

    End Sub

    Private Sub txtPVDC_EditValueChanged(sender As Object, e As EventArgs) Handles txtPVDC.EditValueChanged

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click

    End Sub

    Private Sub ddlEstado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEstado.SelectedIndexChanged

    End Sub

    Private Sub ddlImpuesto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlImpuesto.SelectedIndexChanged

    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click

    End Sub

    Private Sub txtCodigoProductoInterno_DoubleClick(sender As Object, e As EventArgs) Handles txtCodigoProductoInterno.DoubleClick
        Try
            intListadoAyuda = 3
            If intListadoAyuda <> 0 Then
                Dim frmNew As New frmListadoAyuda
                'Timer1.Interval = 200
                'Timer1.Enabled = True
                frmNew.ShowDialog()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
            Exit Sub
        End Try
    End Sub

    Private Sub txtCodigoProducto_DoubleClick(sender As Object, e As EventArgs) Handles txtCodigoProducto.DoubleClick
        Try
            intListadoAyuda = 3
            If intListadoAyuda <> 0 Then
                Dim frmNew As New frmListadoAyuda
                'Timer1.Interval = 200
                'Timer1.Enabled = True
                frmNew.ShowDialog()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Producto")
            Exit Sub
        End Try
    End Sub
End Class
