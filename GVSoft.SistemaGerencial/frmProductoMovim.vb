Imports System.Data.SqlClient
Imports System.Text
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class frmProductoMovim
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
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem12 As System.Windows.Forms.MenuItem
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ComboBox4 As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents TextBox8 As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
    Friend WithEvents ComboBox5 As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox6 As System.Windows.Forms.ComboBox
    Friend WithEvents UltraStatusBar1 As Infragistics.Win.UltraWinStatusBar.UltraStatusBar
    Friend WithEvents bHerramientas As DevComponents.DotNetBar.Bar
    Friend WithEvents cmdOK As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiLimpiar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem4 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiSalir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents TextBox4 As DevComponents.Editors.DoubleInput
    Friend WithEvents TextBox5 As DevComponents.Editors.DoubleInput
    'Friend WithEvents txtNumeroLote As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    ' Friend WithEvents txtObservacion As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents glueVencimiento As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents dtpFechaVencimiento As DevExpress.XtraEditors.DateEdit
    Friend WithEvents txtObservacionII As Windows.Forms.TextBox
    Friend WithEvents cmbMovimientos As Windows.Forms.ComboBox
    Friend WithEvents ComboBox3 As Windows.Forms.ComboBox
    '  Friend WithEvents dtpFechaVencimiento As DevExpress.XtraEditors.DateEdit
    ' Friend WithEvents dtpFechaVencimiento As DateEdit
    Friend WithEvents Label14 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProductoMovim))
        Dim UltraStatusPanel1 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel()
        Dim UltraStatusPanel2 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel()
        Me.MainMenu1 = New System.Windows.Forms.MainMenu(Me.components)
        Me.MenuItem1 = New System.Windows.Forms.MenuItem()
        Me.MenuItem2 = New System.Windows.Forms.MenuItem()
        Me.MenuItem3 = New System.Windows.Forms.MenuItem()
        Me.MenuItem12 = New System.Windows.Forms.MenuItem()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmbMovimientos = New System.Windows.Forms.ComboBox()
        Me.txtObservacionII = New System.Windows.Forms.TextBox()
        Me.dtpFechaVencimiento = New DevExpress.XtraEditors.DateEdit()
        Me.glueVencimiento = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.TextBox5 = New DevComponents.Editors.DoubleInput()
        Me.TextBox4 = New DevComponents.Editors.DoubleInput()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ComboBox6 = New System.Windows.Forms.ComboBox()
        Me.ComboBox5 = New System.Windows.Forms.ComboBox()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ComboBox4 = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ComboBox3 = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.UltraStatusBar1 = New Infragistics.Win.UltraWinStatusBar.UltraStatusBar()
        Me.bHerramientas = New DevComponents.DotNetBar.Bar()
        Me.cmdOK = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem()
        Me.cmdiLimpiar = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem4 = New DevComponents.DotNetBar.LabelItem()
        Me.cmdiSalir = New DevComponents.DotNetBar.ButtonItem()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dtpFechaVencimiento.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFechaVencimiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueVencimiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3, Me.MenuItem12})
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
        'MenuItem12
        '
        Me.MenuItem12.Index = 3
        Me.MenuItem12.Text = "Salir"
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
        'Timer1
        '
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmbMovimientos)
        Me.GroupBox1.Controls.Add(Me.txtObservacionII)
        Me.GroupBox1.Controls.Add(Me.dtpFechaVencimiento)
        Me.GroupBox1.Controls.Add(Me.glueVencimiento)
        Me.GroupBox1.Controls.Add(Me.Label18)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.TextBox5)
        Me.GroupBox1.Controls.Add(Me.TextBox4)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.ComboBox6)
        Me.GroupBox1.Controls.Add(Me.ComboBox5)
        Me.GroupBox1.Controls.Add(Me.TextBox9)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.TextBox8)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.ComboBox4)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.ComboBox3)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.TextBox7)
        Me.GroupBox1.Controls.Add(Me.TextBox6)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.ComboBox2)
        Me.GroupBox1.Controls.Add(Me.TextBox3)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.TextBox2)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(3, 77)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1005, 274)
        Me.GroupBox1.TabIndex = 16
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos de los Movimientos"
        '
        'cmbMovimientos
        '
        Me.cmbMovimientos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMovimientos.Location = New System.Drawing.Point(511, 64)
        Me.cmbMovimientos.Name = "cmbMovimientos"
        Me.cmbMovimientos.Size = New System.Drawing.Size(253, 21)
        Me.cmbMovimientos.TabIndex = 57
        Me.cmbMovimientos.Tag = "Movimientos"
        '
        'txtObservacionII
        '
        Me.txtObservacionII.Location = New System.Drawing.Point(98, 188)
        Me.txtObservacionII.MaxLength = 12
        Me.txtObservacionII.Multiline = True
        Me.txtObservacionII.Name = "txtObservacionII"
        Me.txtObservacionII.Size = New System.Drawing.Size(889, 52)
        Me.txtObservacionII.TabIndex = 56
        Me.txtObservacionII.Tag = "Observacion"
        '
        'dtpFechaVencimiento
        '
        Me.dtpFechaVencimiento.EditValue = ""
        Me.dtpFechaVencimiento.Location = New System.Drawing.Point(845, 158)
        Me.dtpFechaVencimiento.Name = "dtpFechaVencimiento"
        Me.dtpFechaVencimiento.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFechaVencimiento.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFechaVencimiento.Size = New System.Drawing.Size(134, 20)
        Me.dtpFechaVencimiento.TabIndex = 54
        Me.dtpFechaVencimiento.Visible = False
        '
        'glueVencimiento
        '
        Me.glueVencimiento.Location = New System.Drawing.Point(98, 158)
        Me.glueVencimiento.Name = "glueVencimiento"
        Me.glueVencimiento.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueVencimiento.Properties.NullText = ""
        Me.glueVencimiento.Properties.PopupView = Me.GridLookUpEdit1View
        Me.glueVencimiento.Size = New System.Drawing.Size(309, 20)
        Me.glueVencimiento.TabIndex = 53
        Me.glueVencimiento.Visible = False
        '
        'GridLookUpEdit1View
        '
        Me.GridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridLookUpEdit1View.Name = "GridLookUpEdit1View"
        Me.GridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(12, 158)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(76, 13)
        Me.Label18.TabIndex = 52
        Me.Label18.Text = "Vencimiento"
        Me.Label18.Visible = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(13, 188)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(78, 13)
        Me.Label17.TabIndex = 50
        Me.Label17.Text = "Observación"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(728, 158)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(115, 13)
        Me.Label16.TabIndex = 47
        Me.Label16.Text = "Fecha Vencimiento"
        Me.Label16.Visible = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(418, 158)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(79, 13)
        Me.Label15.TabIndex = 45
        Me.Label15.Text = "Numero Lote"
        Me.Label15.Visible = False
        '
        'TextBox5
        '
        '
        '
        '
        Me.TextBox5.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.TextBox5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBox5.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.TextBox5.Increment = 1.0R
        Me.TextBox5.Location = New System.Drawing.Point(284, 96)
        Me.TextBox5.MinValue = 0R
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(129, 20)
        Me.TextBox5.TabIndex = 44
        '
        'TextBox4
        '
        '
        '
        '
        Me.TextBox4.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.TextBox4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBox4.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.TextBox4.Increment = 1.0R
        Me.TextBox4.Location = New System.Drawing.Point(98, 96)
        Me.TextBox4.MinValue = 0R
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(129, 20)
        Me.TextBox4.TabIndex = 43
        '
        'Label14
        '
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(172, 12)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(96, 16)
        Me.Label14.TabIndex = 42
        Me.Label14.Text = "<F5> AYUDA"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ComboBox6
        '
        Me.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox6.Location = New System.Drawing.Point(608, 152)
        Me.ComboBox6.Name = "ComboBox6"
        Me.ComboBox6.Size = New System.Drawing.Size(8, 21)
        Me.ComboBox6.TabIndex = 33
        Me.ComboBox6.Visible = False
        '
        'ComboBox5
        '
        Me.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox5.Location = New System.Drawing.Point(312, 128)
        Me.ComboBox5.Name = "ComboBox5"
        Me.ComboBox5.Size = New System.Drawing.Size(8, 21)
        Me.ComboBox5.TabIndex = 32
        Me.ComboBox5.Visible = False
        '
        'TextBox9
        '
        Me.TextBox9.Location = New System.Drawing.Point(296, 245)
        Me.TextBox9.MaxLength = 12
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New System.Drawing.Size(104, 20)
        Me.TextBox9.TabIndex = 30
        Me.TextBox9.Tag = "Cuenta Haber"
        Me.TextBox9.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(208, 245)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 13)
        Me.Label13.TabIndex = 29
        Me.Label13.Text = "Cuenta Haber"
        Me.Label13.Visible = False
        '
        'TextBox8
        '
        Me.TextBox8.Location = New System.Drawing.Point(98, 245)
        Me.TextBox8.MaxLength = 12
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Size = New System.Drawing.Size(104, 20)
        Me.TextBox8.TabIndex = 28
        Me.TextBox8.Tag = "Cuenta Debe"
        Me.TextBox8.Visible = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(8, 245)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(81, 13)
        Me.Label12.TabIndex = 27
        Me.Label12.Text = "Cuenta Debe"
        Me.Label12.Visible = False
        '
        'ComboBox4
        '
        Me.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox4.Location = New System.Drawing.Point(511, 128)
        Me.ComboBox4.Name = "ComboBox4"
        Me.ComboBox4.Size = New System.Drawing.Size(464, 21)
        Me.ComboBox4.TabIndex = 26
        Me.ComboBox4.Tag = "Agencia Destino del Movimiento"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(418, 128)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(79, 13)
        Me.Label11.TabIndex = 25
        Me.Label11.Text = "A la Agencia"
        '
        'ComboBox3
        '
        Me.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox3.Location = New System.Drawing.Point(98, 128)
        Me.ComboBox3.Name = "ComboBox3"
        Me.ComboBox3.Size = New System.Drawing.Size(309, 21)
        Me.ComboBox3.TabIndex = 24
        Me.ComboBox3.Tag = "Agencia Origen del Movimiento"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(4, 128)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 13)
        Me.Label10.TabIndex = 23
        Me.Label10.Text = "De la Agencia"
        '
        'TextBox7
        '
        Me.TextBox7.Location = New System.Drawing.Point(834, 96)
        Me.TextBox7.MaxLength = 12
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.ReadOnly = True
        Me.TextBox7.Size = New System.Drawing.Size(134, 20)
        Me.TextBox7.TabIndex = 22
        Me.TextBox7.Tag = "Código asignado a la clase"
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox6
        '
        Me.TextBox6.Location = New System.Drawing.Point(511, 96)
        Me.TextBox6.MaxLength = 12
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.ReadOnly = True
        Me.TextBox6.Size = New System.Drawing.Size(200, 20)
        Me.TextBox6.TabIndex = 21
        Me.TextBox6.Tag = "Código asignado a la clase"
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(764, 96)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(67, 13)
        Me.Label9.TabIndex = 20
        Me.Label9.Text = "Costo US$"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(418, 96)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Costo C$"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(226, 96)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 13)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "Cantidad"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 96)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 13)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Total Factura"
        '
        'ComboBox2
        '
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.Items.AddRange(New Object() {"COR"})
        Me.ComboBox2.Location = New System.Drawing.Point(834, 64)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(134, 21)
        Me.ComboBox2.TabIndex = 14
        Me.ComboBox2.Tag = "Moneda del Movimiento"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(98, 64)
        Me.TextBox3.MaxLength = 12
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(211, 20)
        Me.TextBox3.TabIndex = 12
        Me.TextBox3.Tag = "Número de Documento"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(834, 32)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(134, 20)
        Me.DateTimePicker1.TabIndex = 6
        Me.DateTimePicker1.Tag = "Fecha de Ingres"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(789, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Fecha"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(98, 32)
        Me.TextBox1.MaxLength = 50
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(211, 20)
        Me.TextBox1.TabIndex = 2
        Me.TextBox1.Tag = "Código asignado a la clase"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(45, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Código"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(311, 32)
        Me.TextBox2.MaxLength = 30
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(454, 20)
        Me.TextBox2.TabIndex = 3
        Me.TextBox2.Tag = "Descripción del código de la clase ingresada"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 64)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Documento"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(779, 64)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(52, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Moneda"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(418, 64)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Movimiento"
        '
        'UltraStatusBar1
        '
        Me.UltraStatusBar1.Location = New System.Drawing.Point(0, 427)
        Me.UltraStatusBar1.Name = "UltraStatusBar1"
        UltraStatusPanel2.Width = 400
        Me.UltraStatusBar1.Panels.AddRange(New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel() {UltraStatusPanel1, UltraStatusPanel2})
        Me.UltraStatusBar1.Size = New System.Drawing.Size(1223, 23)
        Me.UltraStatusBar1.TabIndex = 17
        Me.UltraStatusBar1.Text = "UltraStatusBar1"
        Me.UltraStatusBar1.ViewStyle = Infragistics.Win.UltraWinStatusBar.ViewStyle.Office2007
        '
        'bHerramientas
        '
        Me.bHerramientas.AntiAlias = True
        Me.bHerramientas.Dock = System.Windows.Forms.DockStyle.Top
        Me.bHerramientas.DockedBorderStyle = DevComponents.DotNetBar.eBorderType.DoubleLine
        Me.bHerramientas.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.cmdOK, Me.LabelItem1, Me.cmdiLimpiar, Me.LabelItem4, Me.cmdiSalir})
        Me.bHerramientas.Location = New System.Drawing.Point(0, 0)
        Me.bHerramientas.MinimumSize = New System.Drawing.Size(0, 50)
        Me.bHerramientas.Name = "bHerramientas"
        Me.bHerramientas.Size = New System.Drawing.Size(1223, 71)
        Me.bHerramientas.Stretch = True
        Me.bHerramientas.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.bHerramientas.TabIndex = 48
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
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Text = "  "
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
        'LabelItem4
        '
        Me.LabelItem4.Name = "LabelItem4"
        Me.LabelItem4.Text = "  "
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
        'frmProductoMovim
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(1223, 450)
        Me.Controls.Add(Me.bHerramientas)
        Me.Controls.Add(Me.UltraStatusBar1)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmProductoMovim"
        Me.Text = "frmProductoMovim"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dtpFechaVencimiento.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFechaVencimiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueVencimiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    Dim lngProducto As Long
    Public cboCollection As New Collection
    Public txtCollection As New Collection
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmProductoMovim"

    Private Sub frmProductoMovim_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        Try
            blnClear = False
            'cboCollection.Add(ComboBox1)
            cboCollection.Add(ComboBox2)
            cboCollection.Add(ComboBox3)
            cboCollection.Add(ComboBox4)
            cboCollection.Add(ComboBox5)
            cboCollection.Add(ComboBox6)
            txtCollection.Add(TextBox1)
            txtCollection.Add(TextBox2)
            txtCollection.Add(TextBox3)
            '  txtCollection.Add(TextBox4)
            'txtCollection.Add(TextBox5)
            txtCollection.Add(TextBox6)
            txtCollection.Add(TextBox7)
            txtCollection.Add(TextBox8)
            txtCollection.Add(TextBox9)
            '  dtpFechaVencimiento.Text = Date.Now().AddDays(30)
            'ComboBox1.Items.Clear()
            'If intAgenciaTraslado = 0 Then
            '    ComboBox1.Items.Add("Devolución Cliente")
            '    ComboBox1.Items.Add("Entrada Compra")
            '    ComboBox1.Items.Add("Remisión Cliente")
            '    ComboBox1.Items.Add("Salida por Baja")
            '    ComboBox1.Items.Add("Traslado")
            '    ComboBox1.Items.Add("Entrada Agencia")
            '    ComboBox1.Items.Add("Salida Agencia")
            '    ComboBox1.Items.Add("Corregir Costos")
            '    ComboBox1.Items.Add("Corrección Kardex Entrada")
            '    ComboBox1.Items.Add("Corrección Kardex Salida")
            '    ComboBox1.Items.Add("Corrección Inventario Físico")
            'Else
            '    ComboBox1.Items.Add("Entrada Agencia")
            '    ComboBox1.Items.Add("Salida Agencia")
            '    ComboBox1.Items.Add("Corrección Inventario Físico")
            '    Label12.Visible = False
            '    Label13.Visible = False
            '    TextBox8.Visible = False
            '    TextBox9.Visible = False
            'End If
            Label11.Visible = False
            ComboBox4.Visible = False
            Iniciar()
            Limpiar()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub

    Private Sub frmProductoMovim_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try

            If e.KeyCode = Keys.Escape Then
                Me.Close()
            ElseIf e.KeyCode = Keys.F3 Then
                Guardar()
            ElseIf e.KeyCode = Keys.F4 Then
                Limpiar()
            ElseIf e.KeyCode = Keys.F5 Then
                If Label14.Visible = True Then
                    intListadoAyuda = 3
                    Dim frmNew As New frmListadoAyuda
                    Timer1.Interval = 200
                    Timer1.Enabled = False
                    frmNew.ShowDialog()
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            MsgBox("Error: ", MsgBoxStyle.Critical, "Error de Datos")
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click, MenuItem2.Click, MenuItem3.Click, MenuItem12.Click

        Select Case sender.text.ToString
            Case "Guardar" : Guardar()
            Case "Cancelar", "Limpiar" : Limpiar()
            Case "Salir" : Me.Close()
        End Select

    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)

        'Select Case ToolBar1.Buttons.IndexOf(e.Button)
        '    Case 0
        '        Guardar()
        '    Case 1, 2
        '        Limpiar()
        '    Case 3
        '        Me.Close()
        'End Select

    End Sub

    Private Sub CargaDetalleExistenciaxProducto()
        Dim dtDatos As DataTable = Nothing

        Try
            If lngRegAgencia > 0 AndAlso TextBox1.Text.Trim().Length > 0 Then
                dtDatos = Nothing
                dtDatos = RNProduto.ObtieneDetalleExistenciaProductos(lngRegAgencia, TextBox1.Text.Trim())
                glueVencimiento.Properties.DataSource = dtDatos
                glueVencimiento.Properties.DisplayMember = "Valor"
                glueVencimiento.Properties.ValueMember = "Valor"

                glueVencimiento.Properties.View.PopulateColumns(glueVencimiento.Properties.DataSource)

                glueVencimiento.Properties.View.Columns("FechaVenceProductoNum").Visible = False
                glueVencimiento.Properties.View.Columns("Valor").Visible = False
                glueVencimiento.Properties.View.OptionsBehavior.AutoPopulateColumns = True
                glueVencimiento.Properties.View.BestFitColumns()

            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub

    Sub Guardar()


        Me.Cursor = Cursors.WaitCursor
        Try
            Dim lnTotalFactura As Double = 0
            Dim lnCantidad As Double = 0
            Dim lnCosto As Double = 0
            Dim lnSaldo As Double = 0
            Dim lnCantidadConver As Double = 0
            Dim strTipoMov As String
            Dim ldFechaVencimiento As DateTime = Nothing
            Dim lngNumTiempo As Long = 0
            Dim lsFechaVence As String = String.Empty
            Dim lngNumFecha As Long = 0
            Dim lngAgencia01, lngAgencia02 As Byte
            Dim loParametroEmpresa As SEParametroEmpresa = Nothing
            Dim ldrRegistro As DataRow = Nothing
            Dim lsNumeroLote As String = String.Empty

            If SUConversiones.ConvierteAInt(ComboBox3.SelectedValue) <= 0 Then
                ComboBox3.Focus()
                MsgBox("Tiene que escoger la agencia a trasladar.  Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
            'If ComboBox4.SelectedItem = "" And ComboBox1.SelectedItem = "Traslado" Then
            ' If SUConversiones.ConvierteAInt(ComboBox4.SelectedValue) <= 0 And ComboBox1.SelectedItem = "Traslado" Then
            If SUConversiones.ConvierteAInt(ComboBox4.SelectedValue) <= 0 And cmbMovimientos.SelectedValue = "Traslado" Then

                ComboBox4.Focus()
                MsgBox("Tiene que escoger la agencia a trasladar.  Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                Me.Cursor = Cursors.Default
                Exit Sub
            End If

            loParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()

            strTipoMov = ""
            lngNumFecha = 0
            lngRegistro = 0
            lngAgencia01 = 0
            lngAgencia02 = 0
            lngNumTiempo = 0
            lngNumTiempo = Format(Now, "Hmmss")
            lngNumFecha = Format(DateTimePicker1.Value, "yyyyMMdd")
            'ComboBox5.SelectedIndex = ComboBox3.SelectedIndex
            'lngAgencia01 = ComboBox5.SelectedItem
            lngAgencia01 = SUConversiones.ConvierteAInt(ComboBox3.SelectedValue)
            If lngAgencia01 = 0 Then
                ComboBox5.Focus()
                MsgBox("Favor seleccionar la sucursal.  Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                Me.Cursor = Cursors.Default
                Exit Sub
            End If
            'ComboBox6.SelectedIndex = ComboBox4.SelectedIndex
            'lngAgencia02 = ComboBox6.SelectedItem
            lngAgencia02 = SUConversiones.ConvierteAInt(ComboBox4.SelectedValue)
            'If intAgenciaTraslado = 0 Then
            '    Select Case ComboBox1.SelectedIndex
            '        Case 0 : strTipoMov = "DC"
            '        Case 1 : strTipoMov = "EC"
            '        Case 2 : strTipoMov = "RC"
            '        Case 3 : strTipoMov = "SB"
            '        Case 4 : strTipoMov = "TO"
            '        Case 5 : strTipoMov = "EA"
            '        Case 6 : strTipoMov = "SA"
            '        Case 7 : strTipoMov = "CC"
            '        Case 8 : strTipoMov = "CKE"
            '        Case 9 : strTipoMov = "CKS"
            '        Case 10 : strTipoMov = "IF"
            '    End Select
            'Else
            '    Select Case ComboBox1.SelectedIndex
            '        Case 0 : strTipoMov = "EA"
            '        Case 1 : strTipoMov = "SA"
            '    End Select
            'End If
            strTipoMov = cmbMovimientos.SelectedValue
            lnTotalFactura = SUConversiones.ConvierteADouble(TextBox4.Text)
            lnCantidad = SUConversiones.ConvierteADouble(TextBox5.Text)
            lnCosto = SUConversiones.ConvierteADouble(TextBox6.Text)
            lnSaldo = SUConversiones.ConvierteADouble(TextBox4.Text)
            lnCantidadConver = 0
            lnCantidadConver = SUConversiones.ConvierteADouble(TextBox5.Text)


            'If strTipoMov = "CC" Then
            '    lnCantidad = 0
            '    lnCosto = 0
            'End If
            If intAgenciaTraslado <> 0 Then
                lnSaldo = 0
            End If
            If intAgenciaTraslado <> 0 Then
                lnSaldo = 0
            End If
            lsFechaVence = String.Empty
            'lsNumeroLote = txtNumeroLote.Text.Trim()

            'If loParametroEmpresa.ControlaInventarioxFechaVencimiento = 1 Then
            '    If glueVencimiento.GetSelectedDataRow() Is Nothing AndAlso dtpFechaVencimiento.EditValue.ToString().Trim().Equals(String.Empty) Then
            '        MsgBox("Favor indicar fecha de vencimiento del producto ", MsgBoxStyle.Critical, "Aplicación Satisfactoria")
            '        Exit Sub
            '    End If
            '    If Not dtpFechaVencimiento.EditValue.ToString().Trim().Equals(String.Empty) Then
            '        ldFechaVencimiento = New DateTime(dtpFechaVencimiento.EditValue.Year, dtpFechaVencimiento.EditValue.Month, dtpFechaVencimiento.EditValue.Day)
            '        lsFechaVence = Format(ldFechaVencimiento, "yyyyMMdd")
            '    Else
            '        If glueVencimiento.GetSelectedDataRow() Is Nothing Then
            '            MsgBox("Favor indicar fecha de vencimiento del producto ", MsgBoxStyle.Critical, "Aplicación Satisfactoria")
            '            Exit Sub
            '        End If
            '        If glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue) IsNot Nothing Then
            '            ldrRegistro = glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue).row()
            '        End If

            '        lsNumeroLote = String.Empty
            '        lsFechaVence = String.Empty
            '        If ldrRegistro IsNot Nothing Then
            '            lsNumeroLote = ldrRegistro("NumeroLote")
            '            lsFechaVence = ldrRegistro("FechaVenceProductoNum").ToString()

            '        End If

            '    End If

            'End If

            If lnCosto = 0 And lnTotalFactura > 0 And lnCantidad > 0 Then
                lnCosto = lnTotalFactura / lnCantidad
            End If
            Try
                RNInventario.IngresaProductoMovimiento(0, lngNumFecha, lngNumTiempo, lngAgencia01, lngProducto, Format(DateTimePicker1.Value, "dd-MMM-yyyy"), TextBox3.Text,
                                                strTipoMov, "COR", lnTotalFactura, lnCantidad, lnCosto, lnSaldo, TextBox8.Text,
                                                TextBox9.Text, lngRegUsuario, lnCantidadConver, lngProducto, lngAgencia02, 0, lsFechaVence, String.Empty, txtObservacionII.Text, 0)
                MsgBox("Registro Ingresado", MsgBoxStyle.Information, "Aplicación Satisfactoria")
                Limpiar()
            Catch exc As Exception
                sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
                objError.Clase = sNombreClase
                objError.Metodo = sNombreMetodo
                objError.descripcion = exc.Message.ToString()
                SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", exc.Message.ToString(), EventLogEntryType.Error)
                SNError.IngresaError(objError)
                MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
            End Try

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Me.Cursor = Cursors.Default
            MsgBox("Error: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
            Throw ex
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Sub Limpiar()
        Try
            glueVencimiento.Properties.DataSource = Nothing
            DateTimePicker1.Value = Now
            For intIncr = 1 To cboCollection.Count
                cboCollection.Item(intIncr).SelectedIndex = -1
            Next
            For intIncr = 1 To txtCollection.Count
                txtCollection.Item(intIncr).Text = ""
            Next
            'dtpFechaVencimiento.Format = DateTimePickerFormat.Custom
            'dtpFechaVencimiento.CustomFormat = " "
            ' dtpFechaVencimiento.Value = Nothing
            'txtNumeroLote.Text = String.Empty
            'txtObservacion.Text = String.Empty
            'dtpFechaVencimiento.EditValue= Date.Now().AddDays(30)
            dtpFechaVencimiento.EditValue = String.Empty

            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            txtObservacionII.Text = String.Empty
            ComboBox2.SelectedIndex = 0
            cmbMovimientos.SelectedIndex = -1
            TextBox1.Focus()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
        End Try

    End Sub
    Sub ObtieneMovimientos()
        Dim IndicaObtieneRegistro As Int16 = 0
        Try
            'cmbMovimientos.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            RNInventario.CargarComboMovimientosActivos(cmbMovimientos)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub
    Sub Iniciar()

        Try
            RNAgencias.CargarComboAgenciasNormal(ComboBox3, lngRegUsuario)
            If ComboBox3.Items.Count = 1 Then
                ComboBox3.SelectedItem = 0
            End If
            RNAgencias.CargarComboAgenciasxIdAgenciaExcluyendoIdAenciaParametro(ComboBox4, lngRegUsuario)
            ObtieneMovimientos()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'MsgBox("Error: ", MsgBoxStyle.Critical, "Error de Datos")
            Throw ex
        End Try
    End Sub

    Function UbicarCodigo(ByVal strDato As String) As Boolean

        Try
            TextBox2.Text = ""
            lngProducto = 0
            dtrAgro2K = Nothing
            dtrAgro2K = RNProduto.UbicarProducto(strDato)
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    ' lngProducto = dtrAgro2K.GetValue(0)
                    lngProducto = SUConversiones.ConvierteAInt(dtrAgro2K.Item("Registro"))
                    'TextBox2.Text = dtrAgro2K.GetValue(1) & " " & dtrAgro2K.GetValue(2)
                    TextBox2.Text = dtrAgro2K.Item("Descripcion") & " " & dtrAgro2K.Item("Codigo")
                End While
            End If
            dtrAgro2K = Nothing

            If TextBox2.Text = String.Empty Then
                UbicarCodigo = False
            Else
                UbicarCodigo = True
            End If
            DateTimePicker1.Focus()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try


    End Function

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.GotFocus, TextBox5.GotFocus, TextBox4.GotFocus, TextBox2.GotFocus, DateTimePicker1.GotFocus
        Try
            Label14.Visible = False
            If sender.name = "TextBox1" Then
                Label14.Visible = True
            End If
            'StatusBar1.Panels.Item(0).Text = IIf(sender.name = "TextBox1", "Código", IIf(sender.name = "TextBox2", "Descripción", "Estado"))
            UltraStatusBar1.Panels.Item(0).Text = IIf(sender.name = "TextBox1", "Código", IIf(sender.name = "TextBox2", "Descripción", "Estado"))
            'StatusBar1.Panels.Item(1).Text = sender.tag
            UltraStatusBar1.Panels.Item(1).Text = sender.tag
            If sender.name <> "DateTimePicker1" And sender.name <> "TextBox4" And sender.name <> "TextBox5" Then
                sender.selectall()
            End If
            If blnUbicar Then
                ObtengoDatosListadoAyuda()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbMovimientos.KeyDown, ComboBox2.KeyDown, ComboBox3.KeyDown, ComboBox4.KeyDown, TextBox1.KeyDown, TextBox3.KeyDown, TextBox4.KeyDown, TextBox5.KeyDown, TextBox6.KeyDown, TextBox7.KeyDown, TextBox8.KeyDown, TextBox9.KeyDown, DateTimePicker1.KeyDown, dtpFechaVencimiento.KeyDown ', dtpFechaVencimiento.KeyDown
        'Dim dtDatos As DataTable = Nothing
        'Dim ldrRegistro As DataRow = Nothing
        'Dim lsNumeroLote As String = String.Empty
        'Dim lsFechaVence As String = String.Empty
        'Dim lnFechaVencimiento As Integer = 0
        Try
            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                CargaComboVencimiento()
            End If

            If e.KeyCode = Keys.Enter Then

                Select Case sender.name.ToString
                    Case "TextBox1" : DateTimePicker1.Focus()
                        blnUbicar = False
                        If UbicarCodigo(TextBox1.Text) = False Then
                            MsgBox("El Código de Producto no está registrado", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                            TextBox1.Focus()
                        End If
                        'If lngRegAgencia > 0 Then
                        '    dtDatos = Nothing
                        '    dtDatos = RNProduto.ObtieneDetalleExistenciaProductos(lngRegAgencia, TextBox1.Text.Trim())
                        '    glueVencimiento.Properties.DataSource = dtDatos
                        '    glueVencimiento.Properties.DisplayMember = "Valor"
                        '    glueVencimiento.Properties.ValueMember = "FechaVenceProductoNum"

                        '    glueVencimiento.Properties.View.PopulateColumns(glueVencimiento.Properties.DataSource)

                        '    glueVencimiento.Properties.View.Columns("FechaVenceProductoNum").Visible = False
                        '    glueVencimiento.Properties.View.Columns("Valor").Visible = False
                        '    glueVencimiento.Properties.View.OptionsBehavior.AutoPopulateColumns = True
                        '    glueVencimiento.Properties.View.BestFitColumns()

                        '    If glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue) IsNot Nothing Then
                        '        ldrRegistro = glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue).row()
                        '    End If

                        '    lsNumeroLote = String.Empty
                        '    lsFechaVence = String.Empty
                        '    If ldrRegistro IsNot Nothing Then
                        '        lsNumeroLote = ldrRegistro("NumeroLote")
                        '        lsFechaVence = ldrRegistro("FechaVenceProductoNum").ToString()
                        '    End If
                        '    txtNumeroLote.Text = lsNumeroLote
                        '    If lsFechaVence.Trim().Length >= 8 Then
                        '        dtpFechaVencimiento.EditValue = New DateTime(SUConversiones.ConvierteAInt(lsFechaVence.Substring(0, 4)), SUConversiones.ConvierteAInt(lsFechaVence.Substring(4, 2)), SUConversiones.ConvierteAInt(lsFechaVence.Substring(6, 2)))
                        '    End If
                        'End If
                    Case "DateTimePicker1" : TextBox3.Focus()
                    Case "TextBox3" : cmbMovimientos.Focus()
                    Case "ComboBox1" : ComboBox2.Focus()
                    Case "ComboBox2" : TextBox4.Focus()
                    Case "TextBox4" : TextBox5.Focus()
                        If IsNumeric(Trim(TextBox4.Text)) = False Then
                            MsgBox("El Valor Ingresado Tiene que Ser Numerico.", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                            TextBox4.Text = "0.00"
                            TextBox4.Focus()
                        End If
                    Case "TextBox5" : ComboBox3.Focus()
                        If IsNumeric(Trim(TextBox5.Text)) = False Then
                            MsgBox("El Valor Ingresado Tiene que Ser Numerico.", MsgBoxStyle.Critical, "Error en Ingreso de Dato")
                            TextBox5.Text = "0.00"
                            TextBox5.Focus()
                        Else
                            If SUConversiones.ConvierteADouble(TextBox4.Text) > 0 Then
                                If ConvierteADouble(TextBox5.Text.Trim()) = 0 Then
                                    TextBox5.Text = 1
                                End If
                                TextBox6.Text = Format(SUConversiones.ConvierteADouble(TextBox4.Text) / SUConversiones.ConvierteADouble(TextBox5.Text), "#,##0.#0")
                            End If
                            cmbMovimientos.Focus()
                        End If
                    Case "TextBox6" : TextBox7.Focus()
                    Case "TextBox7" : cmbMovimientos.Focus()
                    'Case "TextBox7" : glueVencimiento.Focus()
                    Case "cmbMovimientos"
                        If ComboBox4.Visible = True Then
                            ComboBox4.Focus()
                        Else
                            'TextBox8.Focus()
                            'txtNumeroLote.Focus()
                            glueVencimiento.Focus()
                        End If
                        'If ComboBox1.SelectedIndex <> 1 And ComboBox1.SelectedIndex <> 5 And ComboBox1.SelectedIndex <> 7 And ComboBox1.SelectedIndex <> 8 Then
                        '    '  ComboBox5.SelectedIndex = ComboBox3.SelectedIndex
                        '    ' lngRegAgencia = ComboBox5.SelectedItem
                        '    lngRegAgencia = SUConversiones.ConvierteAInt(ComboBox3.SelectedValue)
                        '    dtrAgro2K = Nothing
                        '    dtrAgro2K = RNProduto.ObtieneDetalleProducto(lngProducto, lngRegAgencia)
                        '    If dtrAgro2K IsNot Nothing Then
                        '        While dtrAgro2K.Read
                        '            TextBox6.Text = dtrAgro2K.GetValue(0)
                        '        End While
                        '    End If
                        '    dtrAgro2K = Nothing
                        '    TextBox4.Text = Format(SUConversiones.ConvierteADouble(TextBox5.Text) * SUConversiones.ConvierteADouble(TextBox6.Text), "#,##0.#0")
                        'End If
                   ' Case "glueVencimiento" : txtNumeroLote.Focus()
                    'Case "txtNumeroLote" : dtpFechaVencimiento.Focus()
                    Case "ComboBox3" : If ComboBox4.Visible = True Then
                            ComboBox4.Focus()
                        Else
                            ' txtObservacion.Focus()
                        End If
                    Case "txtObservacion" : TextBox8.Focus()
                    'Case "ComboBox4" : txtNumeroLote.Focus()
                    Case "TextBox8" : TextBox9.Focus()
                    Case "TextBox9" : TextBox1.Focus()
                End Select
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Movimiento inventario")
        End Try

    End Sub

    Private Sub CargaComboVencimiento()
        Dim lnIdAgencia As Integer = 0
        Dim dtDatos As DataTable = Nothing
        Dim ldrRegistro As DataRow = Nothing
        Dim lsNumeroLote As String = String.Empty
        Dim lsFechaVence As String = String.Empty
        Dim lnFechaVencimiento As Integer = 0
        Try
            lnIdAgencia = SUConversiones.ConvierteAInt(ComboBox3.SelectedValue)
            If lnIdAgencia > 0 Then
                dtDatos = Nothing
                dtDatos = RNProduto.ObtieneDetalleExistenciaProductos(lnIdAgencia, TextBox1.Text.Trim())
                glueVencimiento.Properties.DataSource = dtDatos
                glueVencimiento.Properties.DisplayMember = "Valor"
                glueVencimiento.Properties.ValueMember = "Valor"

                glueVencimiento.Properties.View.PopulateColumns(glueVencimiento.Properties.DataSource)

                glueVencimiento.Properties.View.Columns("FechaVenceProductoNum").Visible = False
                glueVencimiento.Properties.View.Columns("Valor").Visible = False
                glueVencimiento.Properties.View.OptionsBehavior.AutoPopulateColumns = True
                glueVencimiento.Properties.View.BestFitColumns()

                If glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue) IsNot Nothing Then
                    ldrRegistro = glueVencimiento.Properties.GetRowByKeyValue(glueVencimiento.EditValue).row()
                End If

                lsNumeroLote = String.Empty
                lsFechaVence = String.Empty
                If ldrRegistro IsNot Nothing Then
                    lsNumeroLote = ldrRegistro("NumeroLote")
                    lsFechaVence = ldrRegistro("FechaVenceProductoNum").ToString()
                End If
                'txtNumeroLote.Text = lsNumeroLote
                If lsFechaVence.Trim().Length >= 8 Then
                    dtpFechaVencimiento.EditValue = New DateTime(SUConversiones.ConvierteAInt(lsFechaVence.Substring(0, 4)), SUConversiones.ConvierteAInt(lsFechaVence.Substring(4, 2)), SUConversiones.ConvierteAInt(lsFechaVence.Substring(6, 2)))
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
        End Try
    End Sub
    Private Sub cmbMovimientos_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            'If intAgenciaTraslado = 0 Then
            '    If ComboBox1.SelectedIndex <> 4 Then
            '        Label11.Visible = False
            '        ComboBox4.Visible = False
            '    ElseIf ComboBox1.SelectedIndex = 4 Then
            '        Label11.Visible = True
            '        ComboBox4.Visible = True
            '    End If
            '    If ComboBox1.SelectedIndex >= 0 And ComboBox1.SelectedIndex <= 2 Then
            '        Label10.Text = "A la Agencia"
            '    Else
            '        Label10.Text = "De la Agencia"
            '    End If
            'Else
            '    If ComboBox1.SelectedIndex = 0 Then
            '        Label10.Text = "A la Agencia"
            '    Else
            '        Label10.Text = "De la Agencia"
            '    End If
            'End If
            If cmbMovimientos.SelectedValue = "TD" Or cmbMovimientos.SelectedValue = "TO" Then
                Label11.Visible = True
                ComboBox4.Visible = True
                Label10.Text = "De la Agencia"
            Else
                Label11.Visible = False
                ComboBox4.Visible = False
                Label10.Text = "A la Agencia"
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            If blnUbicar = True Then
                blnUbicar = False
                Timer1.Enabled = False
                If strUbicar <> "" Then
                    TextBox1.Text = strUbicar
                    UbicarCodigo(TextBox1.Text)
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
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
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
            'Timer1.Stop()
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
            Exit Sub
        End Try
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
            'Timer1.Stop()
            MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
            Exit Sub
        End Try

    End Sub

    Private Sub cmdiSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub
    Private Sub ObtengoDatosListadoAyuda()
        Try
            If blnUbicar = True Then
                blnUbicar = False
                If strUbicar <> "" Then
                    Select Case intListadoAyuda
                        Case 3 : TextBox1.Text = strUbicar : UbicarProducto(TextBox1.Text)
                    End Select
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
            'Timer1.Stop()
            'MsgBox("Hubo un error al tratar de realizar la acción. Detalle: " + ex.Message, MsgBoxStyle.Critical, "Error de Datos")
            'Exit Sub
        End Try
    End Sub

    Function UbicarProducto(ByVal strDato As String) As Boolean

        Dim strDescrip As String = String.Empty
        Dim strUnidad As String = String.Empty
        lngRegistro = 0
        Dim intImpuesto As Integer = 0
        strQuery = ""
        Try
            'strQuery = "Select P.Descripcion, U.Codigo, P.Registro, P.Impuesto from prm_Productos P, prm_Unidades U "
            'strQuery = strQuery + "Where P.Codigo = '" & strDato & "' AND P.RegUnidad = U.Registro AND P.Estado = 0"
            dtrAgro2K = Nothing
            dtrAgro2K = RNProduto.UbicarProductoParaInventario(strDato)
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    'strDescrip = dtrAgro2K.GetValue(0)
                    strDescrip = String.Empty
                    strDescrip = dtrAgro2K.Item("Descripcion")
                    'strUnidad = dtrAgro2K.GetValue(1)
                    strUnidad = String.Empty
                    strUnidad = dtrAgro2K.Item("CodigoUnidad")
                    'lngRegistro = dtrAgro2K.GetValue(2)
                    lngRegistro = 0
                    lngRegistro = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                    'intImpuesto = dtrAgro2K.GetValue(3)
                    lngProducto = 0
                    lngProducto = SUConversiones.ConvierteAInt(dtrAgro2K.Item("registro"))
                End While
            End If
            dtrAgro2K = Nothing
            If lngRegistro = 0 Then
                UbicarProducto = False
                Exit Function
            End If
            TextBox2.Text = strDescrip
            UbicarProducto = True
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: ", MsgBoxStyle.Critical, "Error de Datos")
        End Try


    End Function

    Private Sub TextBox1_DoubleClick(sender As Object, e As EventArgs) Handles TextBox1.DoubleClick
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
            Throw ex
            'MsgBox("Error: ", MsgBoxStyle.Critical, "Error de Datos")
        End Try

    End Sub
End Class
