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

Public Class frmRecibosNTC
    Inherits DevComponents.DotNetBar.Office2007Form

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
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox13 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox11 As System.Windows.Forms.TextBox
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents TextBox12 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents RichTextBox3 As System.Windows.Forms.RichTextBox
    Friend WithEvents RichTextBox2 As System.Windows.Forms.RichTextBox
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox15 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox14 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox10 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox8 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem11 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem15 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem12 As System.Windows.Forms.MenuItem
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents UltraStatusBar1 As Infragistics.Win.UltraWinStatusBar.UltraStatusBar
    Friend WithEvents bHerramientas As DevComponents.DotNetBar.Bar
    Friend WithEvents cmdOK As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents CmdAnular As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem3 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiLimpiar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem4 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdBuscar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem5 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdImprimir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents cmdiSalir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents dgvxPagosFacturas As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents NumFactura As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FechaEmis As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FechaVenc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SaldoFact As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PorcDescuentoFact As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents MontoDescuentoFact As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Monto As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents NvoSaldo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Interes As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents MantValor As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PorAplicar As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Label23 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRecibosNTC))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim UltraStatusPanel1 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel
        Dim UltraStatusPanel2 As Infragistics.Win.UltraWinStatusBar.UltraStatusPanel = New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.TextBox13 = New System.Windows.Forms.TextBox
        Me.TextBox11 = New System.Windows.Forms.TextBox
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
        Me.TextBox12 = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.RichTextBox3 = New System.Windows.Forms.RichTextBox
        Me.RichTextBox2 = New System.Windows.Forms.RichTextBox
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.TextBox15 = New System.Windows.Forms.TextBox
        Me.TextBox14 = New System.Windows.Forms.TextBox
        Me.TextBox10 = New System.Windows.Forms.TextBox
        Me.TextBox9 = New System.Windows.Forms.TextBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.TextBox5 = New System.Windows.Forms.TextBox
        Me.TextBox8 = New System.Windows.Forms.TextBox
        Me.TextBox7 = New System.Windows.Forms.TextBox
        Me.TextBox6 = New System.Windows.Forms.TextBox
        Me.TextBox4 = New System.Windows.Forms.TextBox
        Me.TextBox3 = New System.Windows.Forms.TextBox
        Me.TextBox2 = New System.Windows.Forms.TextBox
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.MainMenu1 = New System.Windows.Forms.MainMenu(Me.components)
        Me.MenuItem1 = New System.Windows.Forms.MenuItem
        Me.MenuItem2 = New System.Windows.Forms.MenuItem
        Me.MenuItem3 = New System.Windows.Forms.MenuItem
        Me.MenuItem11 = New System.Windows.Forms.MenuItem
        Me.MenuItem15 = New System.Windows.Forms.MenuItem
        Me.MenuItem12 = New System.Windows.Forms.MenuItem
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.dgvxPagosFacturas = New DevComponents.DotNetBar.Controls.DataGridViewX
        Me.NumFactura = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FechaEmis = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FechaVenc = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SaldoFact = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PorcDescuentoFact = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.MontoDescuentoFact = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.Monto = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.NvoSaldo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Interes = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.MantValor = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.PorAplicar = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
        Me.UltraStatusBar1 = New Infragistics.Win.UltraWinStatusBar.UltraStatusBar
        Me.bHerramientas = New DevComponents.DotNetBar.Bar
        Me.cmdOK = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem
        Me.CmdAnular = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem3 = New DevComponents.DotNetBar.LabelItem
        Me.cmdiLimpiar = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem4 = New DevComponents.DotNetBar.LabelItem
        Me.cmdBuscar = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem5 = New DevComponents.DotNetBar.LabelItem
        Me.cmdImprimir = New DevComponents.DotNetBar.ButtonItem
        Me.LabelItem2 = New DevComponents.DotNetBar.LabelItem
        Me.cmdiSalir = New DevComponents.DotNetBar.ButtonItem
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.dgvxPagosFacturas, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label23)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.TextBox13)
        Me.GroupBox3.Controls.Add(Me.TextBox11)
        Me.GroupBox3.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox3.Controls.Add(Me.TextBox12)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(0, 221)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(680, 64)
        Me.GroupBox3.TabIndex = 44
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Nota de Crédito"
        '
        'Label23
        '
        Me.Label23.Location = New System.Drawing.Point(496, 40)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(64, 16)
        Me.Label23.TabIndex = 33
        Me.Label23.Visible = False
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(616, 40)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 16)
        Me.Label7.TabIndex = 23
        Me.Label7.Text = "Label7"
        Me.Label7.Visible = False
        '
        'Label15
        '
        Me.Label15.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label15.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label15.Location = New System.Drawing.Point(576, 24)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(96, 16)
        Me.Label15.TabIndex = 22
        Me.Label15.Text = "0.00"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(512, 24)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(66, 13)
        Me.Label14.TabIndex = 21
        Me.Label14.Text = "Disponible"
        '
        'TextBox13
        '
        Me.TextBox13.Location = New System.Drawing.Point(360, 40)
        Me.TextBox13.MaxLength = 7995
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.TextBox13.Size = New System.Drawing.Size(8, 20)
        Me.TextBox13.TabIndex = 19
        Me.TextBox13.TabStop = False
        Me.TextBox13.Tag = "Descripción/Concepto"
        Me.TextBox13.Visible = False
        '
        'TextBox11
        '
        Me.TextBox11.Location = New System.Drawing.Point(56, 24)
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(88, 20)
        Me.TextBox11.TabIndex = 9
        Me.TextBox11.Tag = "Monto del Recibo a Elaborar"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = ""
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(216, 24)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(112, 20)
        Me.DateTimePicker1.TabIndex = 10
        Me.DateTimePicker1.Tag = "Fecha del Recibo a Elaborar"
        '
        'TextBox12
        '
        Me.TextBox12.Location = New System.Drawing.Point(392, 24)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(96, 20)
        Me.TextBox12.TabIndex = 11
        Me.TextBox12.Tag = "Número del Recibo a Elaborar"
        Me.TextBox12.Text = "0.00"
        Me.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(352, 24)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(42, 13)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Monto"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(168, 24)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Fecha"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 24)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(50, 13)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Número"
        '
        'Timer1
        '
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.RichTextBox3)
        Me.GroupBox2.Controls.Add(Me.RichTextBox2)
        Me.GroupBox2.Controls.Add(Me.RichTextBox1)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 287)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(680, 127)
        Me.GroupBox2.TabIndex = 42
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Descripciones y Conceptos"
        '
        'RichTextBox3
        '
        Me.RichTextBox3.Location = New System.Drawing.Point(560, 16)
        Me.RichTextBox3.Name = "RichTextBox3"
        Me.RichTextBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RichTextBox3.Size = New System.Drawing.Size(112, 105)
        Me.RichTextBox3.TabIndex = 30
        Me.RichTextBox3.Text = "RichTextBox3"
        '
        'RichTextBox2
        '
        Me.RichTextBox2.Location = New System.Drawing.Point(448, 16)
        Me.RichTextBox2.Name = "RichTextBox2"
        Me.RichTextBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RichTextBox2.Size = New System.Drawing.Size(112, 105)
        Me.RichTextBox2.TabIndex = 29
        Me.RichTextBox2.Text = "RichTextBox2"
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Location = New System.Drawing.Point(8, 16)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(440, 105)
        Me.RichTextBox1.TabIndex = 28
        Me.RichTextBox1.Text = "RichTextBox1"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TextBox15)
        Me.GroupBox1.Controls.Add(Me.TextBox14)
        Me.GroupBox1.Controls.Add(Me.TextBox10)
        Me.GroupBox1.Controls.Add(Me.TextBox9)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.TextBox5)
        Me.GroupBox1.Controls.Add(Me.TextBox8)
        Me.GroupBox1.Controls.Add(Me.TextBox7)
        Me.GroupBox1.Controls.Add(Me.TextBox6)
        Me.GroupBox1.Controls.Add(Me.TextBox4)
        Me.GroupBox1.Controls.Add(Me.TextBox3)
        Me.GroupBox1.Controls.Add(Me.TextBox2)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 72)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(680, 147)
        Me.GroupBox1.TabIndex = 41
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Clientes"
        '
        'TextBox15
        '
        Me.TextBox15.Location = New System.Drawing.Point(656, 88)
        Me.TextBox15.Name = "TextBox15"
        Me.TextBox15.ReadOnly = True
        Me.TextBox15.Size = New System.Drawing.Size(8, 20)
        Me.TextBox15.TabIndex = 36
        Me.TextBox15.Tag = "Saldo total del Cliente en Moneda Extranjera Dólares Americanos"
        Me.TextBox15.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox15.Visible = False
        '
        'TextBox14
        '
        Me.TextBox14.Location = New System.Drawing.Point(640, 88)
        Me.TextBox14.Name = "TextBox14"
        Me.TextBox14.ReadOnly = True
        Me.TextBox14.Size = New System.Drawing.Size(8, 20)
        Me.TextBox14.TabIndex = 35
        Me.TextBox14.Tag = "Saldo total del Cliente en Moneda Extranjera Dólares Americanos"
        Me.TextBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox14.Visible = False
        '
        'TextBox10
        '
        Me.TextBox10.Location = New System.Drawing.Point(536, 120)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.ReadOnly = True
        Me.TextBox10.Size = New System.Drawing.Size(104, 20)
        Me.TextBox10.TabIndex = 8
        Me.TextBox10.Tag = "Saldo total del Cliente en Moneda Extranjera Dólares Americanos"
        Me.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox9
        '
        Me.TextBox9.Location = New System.Drawing.Point(424, 120)
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.ReadOnly = True
        Me.TextBox9.Size = New System.Drawing.Size(104, 20)
        Me.TextBox9.TabIndex = 7
        Me.TextBox9.Tag = "Saldo total del Cliente en Moneda Extranjera Dólares Americanos"
        Me.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(304, 120)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(119, 13)
        Me.Label21.TabIndex = 34
        Me.Label21.Text = "Saldo Pendiente C$"
        '
        'Label17
        '
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(144, 24)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(80, 24)
        Me.Label17.TabIndex = 33
        Me.Label17.Text = "<F5> AYUDA"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(344, 88)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(54, 13)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Negocio"
        Me.Label4.Visible = False
        '
        'TextBox5
        '
        Me.TextBox5.Location = New System.Drawing.Point(400, 88)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.ReadOnly = True
        Me.TextBox5.Size = New System.Drawing.Size(208, 20)
        Me.TextBox5.TabIndex = 4
        Me.TextBox5.Tag = "Vendedor del Cliente"
        Me.TextBox5.Visible = False
        '
        'TextBox8
        '
        Me.TextBox8.Location = New System.Drawing.Point(176, 120)
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.ReadOnly = True
        Me.TextBox8.Size = New System.Drawing.Size(104, 20)
        Me.TextBox8.TabIndex = 14
        Me.TextBox8.Tag = "Saldo total del Cliente en Moneda Extranjera Dólares Americanos"
        Me.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox7
        '
        Me.TextBox7.Location = New System.Drawing.Point(64, 120)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.ReadOnly = True
        Me.TextBox7.Size = New System.Drawing.Size(104, 20)
        Me.TextBox7.TabIndex = 7
        Me.TextBox7.Tag = "Saldo total del Cliente en Moneda Nacional"
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox6
        '
        Me.TextBox6.Location = New System.Drawing.Point(400, 88)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.ReadOnly = True
        Me.TextBox6.Size = New System.Drawing.Size(208, 20)
        Me.TextBox6.TabIndex = 12
        Me.TextBox6.Tag = "Vendedor del Cliente"
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(96, 88)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.ReadOnly = True
        Me.TextBox4.Size = New System.Drawing.Size(224, 20)
        Me.TextBox4.TabIndex = 3
        Me.TextBox4.Tag = "Departamento donde reside negocio/habitación del cliente"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(72, 56)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.ReadOnly = True
        Me.TextBox3.Size = New System.Drawing.Size(592, 20)
        Me.TextBox3.TabIndex = 2
        Me.TextBox3.Tag = "Dirección del Cliente"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(144, 24)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(520, 20)
        Me.TextBox2.TabIndex = 1
        Me.TextBox2.Tag = "Nombre del Cliente"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(56, 24)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(80, 20)
        Me.TextBox1.TabIndex = 0
        Me.TextBox1.Tag = "Código del Cliente"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 120)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(58, 13)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Saldo C$"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(336, 88)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Vendedor"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 88)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Departamento"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Dirección"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Código"
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3, Me.MenuItem11, Me.MenuItem12})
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
        'MenuItem11
        '
        Me.MenuItem11.Index = 3
        Me.MenuItem11.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem15})
        Me.MenuItem11.Text = "Listados"
        '
        'MenuItem15
        '
        Me.MenuItem15.Index = 0
        Me.MenuItem15.Text = "Clientes"
        '
        'MenuItem12
        '
        Me.MenuItem12.Index = 4
        Me.MenuItem12.Text = "Salir"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dgvxPagosFacturas)
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(0, 416)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(680, 143)
        Me.GroupBox4.TabIndex = 45
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Pagos a Facturas"
        '
        'dgvxPagosFacturas
        '
        Me.dgvxPagosFacturas.AllowUserToAddRows = False
        Me.dgvxPagosFacturas.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvxPagosFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvxPagosFacturas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NumFactura, Me.FechaEmis, Me.FechaVenc, Me.SaldoFact, Me.PorcDescuentoFact, Me.MontoDescuentoFact, Me.Monto, Me.NvoSaldo, Me.Interes, Me.MantValor, Me.PorAplicar})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvxPagosFacturas.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvxPagosFacturas.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.dgvxPagosFacturas.Location = New System.Drawing.Point(8, 15)
        Me.dgvxPagosFacturas.Name = "dgvxPagosFacturas"
        Me.dgvxPagosFacturas.Size = New System.Drawing.Size(664, 121)
        Me.dgvxPagosFacturas.TabIndex = 55
        '
        'NumFactura
        '
        Me.NumFactura.HeaderText = "Numero Factura"
        Me.NumFactura.Name = "NumFactura"
        Me.NumFactura.ReadOnly = True
        '
        'FechaEmis
        '
        Me.FechaEmis.HeaderText = "Fecha Emis."
        Me.FechaEmis.Name = "FechaEmis"
        Me.FechaEmis.ReadOnly = True
        '
        'FechaVenc
        '
        Me.FechaVenc.HeaderText = "Fecha Vence"
        Me.FechaVenc.Name = "FechaVenc"
        Me.FechaVenc.ReadOnly = True
        '
        'SaldoFact
        '
        Me.SaldoFact.HeaderText = "Saldo Factura"
        Me.SaldoFact.Name = "SaldoFact"
        Me.SaldoFact.ReadOnly = True
        '
        'PorcDescuentoFact
        '
        '
        '
        '
        Me.PorcDescuentoFact.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.PorcDescuentoFact.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.PorcDescuentoFact.HeaderText = "Porcentaje Descuento"
        Me.PorcDescuentoFact.Increment = 1
        Me.PorcDescuentoFact.Name = "PorcDescuentoFact"
        Me.PorcDescuentoFact.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PorcDescuentoFact.Visible = False
        '
        'MontoDescuentoFact
        '
        '
        '
        '
        Me.MontoDescuentoFact.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.MontoDescuentoFact.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MontoDescuentoFact.HeaderText = "Monto Descuento"
        Me.MontoDescuentoFact.Increment = 1
        Me.MontoDescuentoFact.Name = "MontoDescuentoFact"
        Me.MontoDescuentoFact.Visible = False
        '
        'Monto
        '
        '
        '
        '
        Me.Monto.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window
        Me.Monto.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Monto.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Monto.BackgroundStyle.TextColor = System.Drawing.SystemColors.ControlText
        Me.Monto.HeaderText = "Monto"
        Me.Monto.Increment = 1
        Me.Monto.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left
        Me.Monto.Name = "Monto"
        Me.Monto.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'NvoSaldo
        '
        Me.NvoSaldo.HeaderText = "Nvo. Saldo"
        Me.NvoSaldo.Name = "NvoSaldo"
        Me.NvoSaldo.ReadOnly = True
        '
        'Interes
        '
        '
        '
        '
        Me.Interes.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window
        Me.Interes.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Interes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Interes.BackgroundStyle.TextColor = System.Drawing.SystemColors.ControlText
        Me.Interes.HeaderText = "Interes"
        Me.Interes.Increment = 1
        Me.Interes.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left
        Me.Interes.Name = "Interes"
        Me.Interes.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Interes.Visible = False
        '
        'MantValor
        '
        '
        '
        '
        Me.MantValor.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.MantValor.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MantValor.HeaderText = "Mant. Valor"
        Me.MantValor.Increment = 1
        Me.MantValor.Name = "MantValor"
        Me.MantValor.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.MantValor.Visible = False
        '
        'PorAplicar
        '
        '
        '
        '
        Me.PorAplicar.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.PorAplicar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.PorAplicar.HeaderText = "Por Aplicar"
        Me.PorAplicar.Increment = 1
        Me.PorAplicar.Name = "PorAplicar"
        Me.PorAplicar.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PorAplicar.Visible = False
        '
        'UltraStatusBar1
        '
        Me.UltraStatusBar1.Location = New System.Drawing.Point(0, 565)
        Me.UltraStatusBar1.Name = "UltraStatusBar1"
        UltraStatusPanel2.Width = 400
        Me.UltraStatusBar1.Panels.AddRange(New Infragistics.Win.UltraWinStatusBar.UltraStatusPanel() {UltraStatusPanel1, UltraStatusPanel2})
        Me.UltraStatusBar1.Size = New System.Drawing.Size(680, 23)
        Me.UltraStatusBar1.TabIndex = 47
        Me.UltraStatusBar1.Text = "UltraStatusBar1"
        Me.UltraStatusBar1.ViewStyle = Infragistics.Win.UltraWinStatusBar.ViewStyle.Office2007
        '
        'bHerramientas
        '
        Me.bHerramientas.AntiAlias = True
        Me.bHerramientas.Dock = System.Windows.Forms.DockStyle.Top
        Me.bHerramientas.DockedBorderStyle = DevComponents.DotNetBar.eBorderType.DoubleLine
        Me.bHerramientas.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.cmdOK, Me.LabelItem1, Me.CmdAnular, Me.LabelItem3, Me.cmdiLimpiar, Me.LabelItem4, Me.cmdBuscar, Me.LabelItem5, Me.cmdImprimir, Me.LabelItem2, Me.cmdiSalir})
        Me.bHerramientas.Location = New System.Drawing.Point(0, 0)
        Me.bHerramientas.MinimumSize = New System.Drawing.Size(0, 50)
        Me.bHerramientas.Name = "bHerramientas"
        Me.bHerramientas.Size = New System.Drawing.Size(680, 71)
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
        Me.CmdAnular.Tooltip = "Anular Recibo"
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
        'LabelItem4
        '
        Me.LabelItem4.Name = "LabelItem4"
        Me.LabelItem4.Text = "  "
        '
        'cmdBuscar
        '
        Me.cmdBuscar.Image = CType(resources.GetObject("cmdBuscar.Image"), System.Drawing.Image)
        Me.cmdBuscar.ImageFixedSize = New System.Drawing.Size(40, 40)
        Me.cmdBuscar.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.cmdBuscar.Name = "cmdBuscar"
        Me.cmdBuscar.Text = "Buscar<F6>"
        Me.cmdBuscar.Tooltip = "Extraer datos del recibo"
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
        Me.cmdImprimir.Text = "Imprimir<F8>"
        Me.cmdImprimir.Tooltip = "Imprimir recibos"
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
        'frmRecibosNTC
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(680, 588)
        Me.Controls.Add(Me.bHerramientas)
        Me.Controls.Add(Me.UltraStatusBar1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmRecibosNTC"
        Me.Text = "frmRecibosNTC"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.dgvxPagosFacturas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraStatusBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bHerramientas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Public txtCollection As New Collection
    Dim SaldoAnterior As Double
    Dim dblMontoRecibo, dblInteresRecibo, dblMntVlrRecibo, dblPendienteRecibo As Double
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmRecibosNTC"

    Private Sub frmRecibosNTC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        blnVistaPrevia = False
        dblMontoReciboNTDNTC = 0

        Try
            Select Case intTipoReciboCaja
                Case ENTipoNotas.NOTA_CREDITO_ELABORAR
                    cmdOK.Visible = True
                    CmdAnular.Visible = False
                    cmdImprimir.Visible = False
                    cmdBuscar.Visible = False
                Case ENTipoNotas.NOTA_CREDITO_CONSULTA
                    cmdOK.Visible = False
                    CmdAnular.Visible = False
                    cmdImprimir.Visible = True
                    cmdBuscar.Visible = True
                Case ENTipoNotas.NOTA_CREDITO_ANULAR
                    cmdOK.Visible = False
                    CmdAnular.Visible = True
                    cmdImprimir.Visible = False
            End Select

            txtCollection.Add(TextBox1)
            txtCollection.Add(TextBox2)
            txtCollection.Add(TextBox3)
            txtCollection.Add(TextBox4)
            txtCollection.Add(TextBox5)
            txtCollection.Add(TextBox6)
            txtCollection.Add(TextBox7)
            txtCollection.Add(TextBox8)
            txtCollection.Add(TextBox9)
            txtCollection.Add(TextBox10)
            txtCollection.Add(TextBox11)
            txtCollection.Add(TextBox12)
            txtCollection.Add(TextBox13)
            txtCollection.Add(TextBox14)
            txtCollection.Add(TextBox15)
            Limpiar()
            If intTipoReciboCaja = 10 Then
                'Me.ToolBar1.Buttons.Item(0).Enabled = False
                cmdOK.Visible = False
            End If
            Label7.Text = intTipoReciboCaja
            For intIncr = 0 To 8
                strVistaPreviaNTCNTD(intIncr) = ""
            Next
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Private Sub frmRecibosNTC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Dim objParametroEmpresa As SEParametroEmpresa = Nothing

        Try
            If e.KeyCode = Keys.Escape Then
                Me.Close()
            ElseIf e.KeyCode = Keys.F3 Then
                intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
                If intTipoReciboCaja = 5 Then

                    objParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()

                    If objParametroEmpresa IsNot Nothing Then
                        If objParametroEmpresa.IndicaAnulaReciboMesAnterior = 0 Then
                            If Year(DateTimePicker1.Value) = Year(Now) And Month(DateTimePicker1.Value) = Month(Now) Then
                            Else
                                MsgBox("El recibo a anular no está en el mes.  No es permitido anularlo.", MsgBoxStyle.Critical, "Recibo Inválido")
                                Exit Sub
                            End If
                        End If
                    End If
                    'If Year(DateTimePicker1.Value) = Year(Now) And Month(DateTimePicker1.Value) = Month(Now) Then
                    'Else
                    '    MsgBox("El recibo a anular no está en el mes.  No es permitido anularlo.", MsgBoxStyle.Critical, "Recibo Inválido")
                    '    Exit Sub
                    'End If
                    Anular()
                ElseIf intTipoReciboCaja = 2 Then
                    Guardar()
                End If
            ElseIf e.KeyCode = Keys.F4 Then
                Limpiar()
            ElseIf e.KeyCode = Keys.F5 Then
                If Label17.Visible = True Then
                    intListadoAyuda = 2
                    Dim frmNew As New frmListadoAyuda
                    'Timer1.Interval = 200
                    'Timer1.Enabled = True
                    frmNew.ShowDialog()
                End If
            ElseIf e.KeyCode = Keys.F6 Then
                intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
                If intTipoReciboCaja <> 2 Then
                    Extraer()
                End If
            ElseIf e.KeyCode = Keys.F7 Then
                intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
                If intTipoReciboCaja = 2 Then
                    VistaPrevia()
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Sub VistaPrevia()

        Try
            intRptCtasCbr = 0
            intRptFactura = 0
            intRptInventario = 0
            intRptImpFactura = 0
            intRptOtros = 0
            intRptImpRecibos = 0
            Dim frmNew As New actrptViewer
            intRptImpRecibos = 10
            blnVistaPrevia = True
            strQuery = ""
            strVistaPreviaNTCNTD(0) = UCase(TextBox11.Text)
            strVistaPreviaNTCNTD(1) = Format(DateTimePicker1.Value, "dd-MMM-yyyy")
            strVistaPreviaNTCNTD(2) = UCase(TextBox2.Text)
            strVistaPreviaNTCNTD(3) = UCase(TextBox1.Text)
            strVistaPreviaNTCNTD(4) = UCase(TextBox3.Text)
            strVistaPreviaNTCNTD(5) = RichTextBox1.Text
            strVistaPreviaNTCNTD(6) = RichTextBox2.Text
            strVistaPreviaNTCNTD(7) = RichTextBox3.Text
            strVistaPreviaNTCNTD(8) = Label23.Text
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
            For intIncr = 0 To 8
                strVistaPreviaNTCNTD(intIncr) = ""
            Next
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem12.Click, MenuItem15.Click

        intListadoAyuda = 0
        intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
        Select Case sender.text.ToString
            Case "Guardar" : Guardar()
            Case "Cancelar", "Limpiar" : Limpiar()
            Case "Clientes" : intListadoAyuda = 2
            Case "&Salir" : Me.Close()
        End Select
        If intListadoAyuda <> 0 Then
            Dim frmNew As New frmListadoAyuda
            'Timer1.Interval = 200
            'Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)

        intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)

    End Sub

    Sub Limpiar()

        Try
            For intIncr = 1 To 15
                txtCollection.Item(intIncr).text = ""
            Next
            TextBox7.Text = "0.00"
            TextBox8.Text = "0.00"
            TextBox9.Text = "0.00"
            TextBox10.Text = "0.00"
            TextBox12.Text = "0.00"
            TextBox14.Text = "0"
            TextBox15.Text = "0"
            If intTipoReciboCaja = 5 Then
                For intIncr = 1 To 15
                    txtCollection.Item(intIncr).readonly = True
                Next
                TextBox1.ReadOnly = False
                TextBox11.ReadOnly = False
            End If
            RichTextBox1.Text = ""
            RichTextBox2.Text = ""
            RichTextBox3.Text = ""
            dgvxPagosFacturas.Rows.Clear()
            TextBox1.Focus()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub Extraer()
        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            If TextBox14.Text = "0" Then
                MsgBox("Tiene que digitar el codigo del cliente.", MsgBoxStyle.Critical, "Error de Dato")
                Exit Sub
            End If
            If TextBox11.Text = "" Then
                MsgBox("Tiene que digitar el número del recibo.", MsgBoxStyle.Critical, "Error de Dato")
                Exit Sub
            End If
            intRptCtasCbr = 0
            intRptFactura = 0
            intRptInventario = 0
            intRptImpFactura = 0
            intRptOtros = 0
            intRptImpRecibos = 0
            Me.Cursor = Cursors.WaitCursor
            TextBox12.Text = "0.00"
            If cnnAgro2K.State = ConnectionState.Open Then
                cnnAgro2K.Close()
            End If
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            strQuery = ""
            strQuery = "select * from tbl_Recibos_Enc e, tbl_Recibos_Det d where "
            strQuery = strQuery + "e.registro = d.registro and e.CliRegistro = " & SUConversiones.ConvierteAInt(TextBox14.Text) & " "
            strQuery = strQuery + "And e.Numero = '" & UCase(TextBox11.Text) & "' And e.TipoRecibo = 2"
            cmdAgro2K.CommandText = strQuery
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                TextBox12.Text = Format(ConvierteADouble(dtrAgro2K.GetValue(6)), "##,##0.#0")
                ' DateTimePicker1.Value = dtrAgro2K.GetValue(16)
                DateTimePicker1.Value = dtrAgro2K.GetValue(1)
                RichTextBox1.Text = dtrAgro2K.GetValue(21)
                RichTextBox2.Text = dtrAgro2K.GetValue(22)
                RichTextBox3.Text = dtrAgro2K.GetValue(23)
                Label23.Text = ""
                If dtrAgro2K.GetValue(20) = 1 Then
                    Label23.Text = "ANULADA"
                End If
                If intTipoReciboCaja = 5 Then
                    If dtrAgro2K.GetValue(20) = 1 Then
                        dtrAgro2K.Close()
                        MsgBox("La Nota de Crédito ya fue anulada.", MsgBoxStyle.Information, "Recibo Anulado")
                        Limpiar()
                        Me.Cursor = Cursors.Default
                        Exit Sub
                    End If
                End If
            End While
            dtrAgro2K.Close()
            If TextBox12.Text = "" Or TextBox12.Text = "0.00" Then
                MsgBox("El número de la Nota de Crédito no es válido.  Verifique.", MsgBoxStyle.Critical, "Error de Datos")
                Exit Sub
            End If
            Me.Cursor = Cursors.Default
            If intTipoReciboCaja = 2 Or intTipoReciboCaja = 10 Then
                ImprimirRecibo()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.GotFocus, TextBox11.GotFocus, TextBox12.GotFocus

        Dim strCampo As String

        Try
            MenuItem15.Visible = False
            strCampo = ""
            Select Case sender.name.ToString
                Case "TextBox1" : Label17.Visible = True : strCampo = "Código" : MenuItem11.Visible = True : MenuItem15.Visible = True
                Case "TextBox11" : strCampo = "Recibo"
                Case "TextBox12" : strCampo = "Monto"
                Case "TextBox13""Descripción"
            End Select
            'StatusBar1.Panels.Item(0).Text = strCampo
            UltraStatusBar1.Panels.Item(0).Text = strCampo
            'StatusBar1.Panels.Item(1).Text = sender.tag
            UltraStatusBar1.Panels.Item(1).Text = sender.tag
            sender.selectall()
            If blnUbicar Then
                ObtieneDatosListadoAyuda()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown, TextBox11.KeyDown, TextBox12.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
                Select Case sender.name.ToString
                    Case "TextBox1"
                        If UbicarCliente(TextBox1.Text) = True Then
                            TextBox11.Focus()
                            If intTipoReciboCaja = 1 Or intTipoReciboCaja = 2 Then
                                LlenarGrid(TextBox1.Text)
                            End If
                        End If
                    Case "TextBox11"
                        TextBox12.Focus()
                        If intTipoReciboCaja = 2 Then
                            UbicarRecibo()
                        ElseIf intTipoReciboCaja <> 2 Then
                            Extraer()
                        End If
                    Case "TextBox12"
                        If TextBox12.Text = "0.00" Or Len(TextBox12.Text) = 0 Then
                            MsgBox("Tiene que ingresar monto a acreditarle al cliente.", MsgBoxStyle.Critical, "Error de Datos")
                            TextBox12.Focus()
                            Exit Sub
                        End If
                        If IsNumeric(TextBox12.Text) = False Then
                            MsgBox("Tiene que ingresar valor númerico a acreditarle al cliente.", MsgBoxStyle.Critical, "Error de Datos")
                            TextBox12.Focus()
                            Exit Sub
                        End If
                        dblMontoReciboNTDNTC = ConvierteADouble(TextBox12.Text)
                        TextBox12.Text = Format(ConvierteADouble(dblMontoReciboNTDNTC), "#,##0.#0")
                        RichTextBox1.Focus()
                        dblMontoRecibo = ConvierteADouble(TextBox12.Text)
                        If dgvxPagosFacturas.Rows.Count >= 1 Then
                            For intIncr = 0 To dgvxPagosFacturas.Rows.Count - 1
                                dblMontoRecibo = dblMontoRecibo - ConvierteADouble(dgvxPagosFacturas.Rows(intIncr).Cells("Monto").Value)
                            Next intIncr
                            Label15.Text = Format(dblMontoRecibo, "#,##0.#0")
                            If ConvierteADouble(Label15.Text) < 0 Then
                                Label15.ForeColor = System.Drawing.Color.Red
                            Else
                                Label15.ForeColor = System.Drawing.Color.Black
                            End If
                        End If
                    Case "TextBox13"
                        TextBox1.Focus()
                End Select
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub UbicarRecibo()
        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            If cnnAgro2K.State = ConnectionState.Open Then
                cnnAgro2K.Close()
            End If
            cnnAgro2K.Open()
            cmdAgro2K.Connection = cnnAgro2K
            strQuery = ""
            strQuery = "select Numero, Estado from tbl_Recibos_Enc E where "
            strQuery = strQuery + "Numero = '" & UCase(TextBox11.Text) & "' And E.TipoRecibo = 2"
            Try
                cmdAgro2K.CommandText = strQuery
                dtrAgro2K = cmdAgro2K.ExecuteReader
                While dtrAgro2K.Read
                    If dtrAgro2K.GetValue(1) = 0 Then
                        MsgBox("La nota de crédito ya fue emitida.", MsgBoxStyle.Critical, "Nota de Crédito Emitida")
                    ElseIf dtrAgro2K.GetValue(1) = 1 Then
                        MsgBox("La nota de crédito ya fue anulada.", MsgBoxStyle.Critical, "Nota de Crédito Anulada")
                    End If
                    TextBox11.Focus()
                    TextBox11.Text = ""
                    Exit While
                End While
            Catch exc As Exception
                MsgBox(exc.Message.ToString)
            End Try
            dtrAgro2K.Close()
            cmdAgro2K.Connection.Close()
            cnnAgro2K.Close()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.LostFocus

        Label17.Visible = False

    End Sub

    Function UbicarCliente(ByVal strDato As String) As Boolean

        Dim strVendedor As String = String.Empty
        Try
            TextBox14.Text = "0"
            TextBox15.Text = "0"
            dtrAgro2K = RNCliente.ObtieneClientexCodigo(strDato)
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    If IsDBNull(dtrAgro2K.GetValue(0)) = False Then
                        TextBox14.Text = dtrAgro2K.GetValue(0)
                    End If
                End While
                dtrAgro2K.Close()
                '  If cnnAgro2K.State = ConnectionState.Open Then
                'cnnAgro2K.Close()
                'End If
                dtrAgro2K = Nothing
                dtrAgro2K = RNCliente.UbicarClientexIdCliente(SUConversiones.ConvierteALong(TextBox14.Text))
                If dtrAgro2K IsNot Nothing Then
                    Limpiar()
                    strVendedor = ""
                    While dtrAgro2K.Read
                        TextBox1.Text = dtrAgro2K.GetValue(0)
                        TextBox2.Text = dtrAgro2K.GetValue(1)
                        TextBox3.Text = dtrAgro2K.GetValue(2)
                        TextBox4.Text = dtrAgro2K.GetValue(3)
                        TextBox5.Text = dtrAgro2K.GetValue(4)
                        TextBox6.Text = dtrAgro2K.GetValue(5)
                        TextBox7.Text = Format(dtrAgro2K.GetValue(6), "#,##0.#0")
                        TextBox8.Text = IIf(dtrAgro2K.GetValue(6) <> 0, Format(dtrAgro2K.GetValue(6) / dblTipoCambio, "#,##0.#0"), "0.00")
                        strVendedor = dtrAgro2K.GetValue(7)
                        TextBox14.Text = dtrAgro2K.GetValue(8)
                        TextBox9.Text = Format(dtrAgro2K.GetValue(9), "#,##0.#0")
                        TextBox10.Text = IIf(dtrAgro2K.GetValue(9) <> 0, Format(dtrAgro2K.GetValue(9) / dblTipoCambio, "#,##0.#0"), "0.00")
                    End While
                    dtrAgro2K.Close()
                End If

                If TextBox2.Text = "" Then
                    UbicarCliente = False
                    'cmdAgro2K.Connection.Close()
                    'cnnAgro2K.Close()
                    Exit Function
                End If

                dtrAgro2K = RNVendedores.ObtieneVendedorxCodigo(strVendedor)
                If dtrAgro2K IsNot Nothing Then
                    While dtrAgro2K.Read
                        If IsDBNull(dtrAgro2K.GetValue(0)) = False Then
                            TextBox15.Text = dtrAgro2K.GetValue(0)
                        End If
                    End While
                    dtrAgro2K.Close()
                    UbicarCliente = True
                End If
            End If
            ' End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error: ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Sub LlenarGrid(ByVal strDato As String)

        Try

            dtrAgro2K = RNRecibos.ObtieneFacturasPendientesxCliente(SUConversiones.ConvierteAInt(TextBox14.Text))
            While dtrAgro2K.Read
                dgvxPagosFacturas.Rows.Add(dtrAgro2K.GetValue(0), dtrAgro2K.GetValue(1), dtrAgro2K.GetValue(2), Format(dtrAgro2K.GetValue(3), "#,##0.#0"), 0, Format(dtrAgro2K.GetValue(3), "#,##0.#0"))
            End While
            dtrAgro2K.Close()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error al intentar llenar el grid ", " Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    
    Sub Guardar()
        Dim objRecibos As SERecibosEncabezado
        Dim Resultado As Object() = New Object(4) {}
        Dim lstDetalleRecibo As List(Of SERecibosDetalle) = Nothing
        Dim lsFechaInicio As String = String.Empty
        Dim lsFechaFin As String = String.Empty
        Dim objReqCampo As Object = Nothing

        blnVistaPrevia = False
        intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
        If intTipoReciboCaja = 2 Then
            If TextBox11.Text <> "" Then
                UbicarRecibo()
            End If
        End If
        If TextBox14.Text = "0" Then
            MsgBox("Tiene que digitar el codigo del cliente.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If TextBox11.Text = "" Then
            MsgBox("Tiene que digitar el número de la nota de crédito.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If TextBox12.Text = "" Then
            MsgBox("Tiene que digitar el monto de la nota de crédito.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If TextBox12.Text = "0.00" Then
            MsgBox("Tiene que digitar el monto de la nota de crédito.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If IsNumeric(TextBox12.Text) = False Then
            MsgBox("El monto de la nota de crédito debe ser numerico.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If ConvierteADouble(TextBox12.Text) <= 0 Then
            MsgBox("El monto de la nota de crédito debe ser mayor que 0.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If ConvierteADouble(Label15.Text) < 0 Then
            MsgBox("La sumatoria de los pagos no pueden ser mayor que el monto del Recibo.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If ConvierteADouble(Label15.Text) > 0 Then
            MsgBox("No puede haber Saldo Disponible para un cliente.", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        'Dim cmdTmp As New SqlCommand("sp_IngRecibosEnc", cnnAgro2K)

        If TextBox1.Text = "" Then
            MsgBox("Tiene que digitar el cliente a quien aplicar la transacción", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If Len(Trim(TextBox12.Text)) = 0 Then
            MsgBox("Tiene que digitar el monto de la transacción", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If IsNumeric(TextBox12.Text) = False Then
            MsgBox("Tiene que digitar el monto de la transacción", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If
        If ConvierteADouble(TextBox12.Text) <= 0 Then
            MsgBox("El monto de la transacción debe ser mayor que 0.00", MsgBoxStyle.Critical, "Error de Dato")
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            TextBox1.Focus()
            objRecibos = New SERecibosEncabezado()
            objRecibos.registro = 0
            objRecibos.fecha = Format(DateTimePicker1.Value, "dd-MMM-yyyy")
            objRecibos.numfecha = Format(DateTimePicker1.Value, "yyyyMMdd")
            objRecibos.cliregistro = SUConversiones.ConvierteAInt(TextBox14.Text)
            objRecibos.vendregistro = SUConversiones.ConvierteAInt(TextBox15.Text)
            objRecibos.numero = UCase(TextBox11.Text)
            objRecibos.monto = ConvierteADouble(TextBox12.Text)
            objRecibos.interes = 0
            objRecibos.retencion = 0
            objRecibos.formapago = 0
            objRecibos.numchqtarj = ""
            objRecibos.nombrebanco = ""
            objRecibos.reciboprov = ""
            objRecibos.descripcion = ""
            objRecibos.usrregistro = lngRegUsuario
            objRecibos.tiporecibo = intTipoReciboCaja
            objRecibos.fecha_ing = DateTimePicker1.Value
            objRecibos.saldofavor = 0
            objRecibos.descr01 = RichTextBox1.Text
            objRecibos.descr02 = RichTextBox2.Text
            objRecibos.descr03 = RichTextBox3.Text

            lstDetalleRecibo = CargarDetalleRecibos()

            If (objRecibos Is Nothing) And (lstDetalleRecibo Is Nothing) Then
                MessageBoxEx.Show("No se pudo obtener alguna de la información necesaria para guardar el Recibo", " Guardar Recibo ", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            RNRecibos.IngresaTransaccionNotaCredito(objRecibos, lstDetalleRecibo)
            MessageBoxEx.Show("Registro Ingresado/Actualizado", "Aplicación Satisfactoria", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'ImprimirRecibo()
            Limpiar()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MessageBoxEx.Show("Error para Ingresar la Nota de Credito", " Guardar Nota de Credito ", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Private Function CargarDetalleRecibos() As List(Of SERecibosDetalle)
        Dim lstDetalleRec As List(Of SERecibosDetalle) = Nothing
        Dim objDetalleRec As SERecibosDetalle
        Dim i As Integer
        Dim dblAbono As Double
        Dim strRecibo As String

        objDetalleRec = New SERecibosDetalle()
        lstDetalleRec = New List(Of SERecibosDetalle)
        Try
            If dgvxPagosFacturas.Rows.Count > 0 Then
                For i = 0 To dgvxPagosFacturas.Rows.Count - 1
                    dblAbono = dgvxPagosFacturas.Rows(i).Cells("Monto").Value
                    If dblAbono <> 0 Then
                        objDetalleRec.registro = 0
                        objDetalleRec.numero = 0
                        If dgvxPagosFacturas.Rows(i).Cells("NvoSaldo").Value = "0.00" Then
                            strRecibo = "Cancelación de la Factura " & dgvxPagosFacturas.Rows(i).Cells("NumFactura").Value
                        Else
                            strRecibo = "Abono a la Factura " & dgvxPagosFacturas.Rows(i).Cells("NumFactura").Value
                        End If
                        objDetalleRec.numero = dgvxPagosFacturas.Rows(i).Cells("NumFactura").Value
                        objDetalleRec.descripcion = strRecibo
                        objDetalleRec.monto = dgvxPagosFacturas.Rows(i).Cells("Monto").Value
                        lstDetalleRec.Add(New SERecibosDetalle(objDetalleRec))
                    End If
                Next
            End If
            Return lstDetalleRec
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

    Sub Anular()

        intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
        Me.Cursor = Cursors.WaitCursor
        Dim lngNumFecha As Integer
        lngNumFecha = 0
        lngNumFecha = Format(DateTimePicker1.Value, "yyyyMMdd")

        Try
            RNRecibos.AnulaNotaCredito(SUConversiones.ConvierteAInt(TextBox14.Text), TextBox11.Text, lngNumFecha, ConvierteADouble(TextBox12.Text), 0, intTipoReciboCaja)
            MsgBox("Recibo Anulado", MsgBoxStyle.Information, "Anulación Satisfactoria")
            Limpiar()
        Catch exc As Exception
            MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
        Finally

        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub CalcularMontosGrid()

        Dim strMonto As String
        Dim dblMonto As Double
        Dim dblSaldo As Double
        Dim strMtoAnt As String
        Dim dblMtoAnt As Double
        Dim intResp As Integer = 0

        Try
            If dgvxPagosFacturas.Rows.Count >= 1 Then
                If dgvxPagosFacturas.CurrentCell.ColumnIndex = 6 Then   'Celda en la que se ingresa el monto del recibo
                    dblMonto = 0
                    strMonto = ""
                    dblMtoAnt = 0
                    strMtoAnt = ""
                    ''strMtoAnt = dgvxPagosFacturas.CurrentCell.Value
                    strMtoAnt = SaldoAnterior
                    strMonto = dgvxPagosFacturas.CurrentCell.Value
                    dblMtoAnt = ConvierteADouble(strMtoAnt)

                    If IsNumeric(Trim(strMonto)) = False Then
                        Exit Sub
                    End If
                    dblMonto = ConvierteADouble(strMonto)
                    If dblMonto < 0 Then
                        MsgBox("El monto a abonar debe ser mayor o igual a 0.00", MsgBoxStyle.Critical, "Error de Dato")
                        dgvxPagosFacturas.CurrentRow.Cells("Monto").Value = SaldoAnterior
                        Exit Sub
                    End If

                    'MontoDesc = dgvxPagosFacturas.CurrentRow.Cells("MontoDescuentoFact").Value

                    dblSaldo = ConvierteADouble(dgvxPagosFacturas.CurrentRow.Cells("SaldoFact").Value)
                    If dblSaldo - dblMonto < 0 Then
                        MsgBox("No es permitido pagar de más una factura.", MsgBoxStyle.Critical, "Error de Dato")
                        dblMontoRecibo = 0
                        dgvxPagosFacturas.CurrentRow.Cells("Monto").Value = SaldoAnterior
                        'dgvxPagosFacturas.CurrentCell.Value = 0
                        Exit Sub
                    End If

                    dgvxPagosFacturas.CurrentRow.Cells("NvoSaldo").Value = Format(dblSaldo - dblMonto, "###,##0.#0")
                    dblMontoRecibo = dblMontoRecibo + dblMtoAnt - dblMonto
                    Label15.Text = Format(dblMontoRecibo, "###,##0.#0")
                    If ConvierteADouble(Label15.Text) < 0 Then
                        Label15.ForeColor = System.Drawing.Color.Red
                    Else
                        Label15.ForeColor = System.Drawing.Color.Black
                    End If

                End If
            End If

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Sub ImprimirRecibo()

        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            intRptOtros = 0
            intRptPresup = 0
            intRptCtasCbr = 0
            intRptFactura = 0
            intRptInventario = 0
            intRptImpFactura = 0
            intRptExportar = 0
            intRptCheques = 0
            intRptImpRecibos = 0
            Dim frmNew As New actrptViewer
            intRptImpRecibos = intTipoReciboCaja
            strVistaPreviaNTCNTD(8) = Label23.Text
            strQuery = ""
            strQuery = "exec sp_ExtraerReciboRpt " & intRptImpRecibos & ", " & SUConversiones.ConvierteAInt(TextBox14.Text) & ", "
            strQuery = strQuery + "'" & UCase(TextBox11.Text) & "', " & Format(DateTimePicker1.Value, "yyyyMMdd") & ""
            'MsgBox(strQuery)
            frmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            frmNew.Show()
            If intTipoReciboCaja = 2 Then
                frmNew.WindowState = FormWindowState.Minimized
                frmNew.Close()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub

    Private Sub ObtieneDatosListadoAyuda()
        Try
            If blnUbicar = True Then
                blnUbicar = False
                If strUbicar <> "" Then
                    Select Case intListadoAyuda
                        Case 2 : TextBox1.Text = strUbicar
                            If UbicarCliente(TextBox1.Text) = True Then
                                TextBox11.Focus()
                                If intTipoReciboCaja = 1 Or intTipoReciboCaja = 2 Then
                                    LlenarGrid(TextBox1.Text)
                                End If
                            End If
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
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Try
            If blnUbicar = True Then
                blnUbicar = False
                Timer1.Enabled = False
                If strUbicar <> "" Then
                    Select Case intListadoAyuda
                        Case 2 : TextBox1.Text = strUbicar
                            If UbicarCliente(TextBox1.Text) = True Then
                                TextBox11.Focus()
                                If intTipoReciboCaja = 1 Or intTipoReciboCaja = 2 Then
                                    LlenarGrid(TextBox1.Text)
                                End If
                            End If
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
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try


    End Sub

    Private Sub TextBox1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.DoubleClick
        Try
            intListadoAyuda = 2
            Dim frmNew As New frmListadoAyuda
            frmNew.ShowDialog()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub TextBox12_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox12.LostFocus

        Try
            If TextBox1.Text <> "" And TextBox11.Text <> "" Then
                If IsNumeric(sender.text) = True Then
                    sender.text = Format(ConvierteADouble(sender.text), "#,##0.#0")
                Else
                    MsgBox("Tiene que ser un valor numérico válido. Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                    sender.focus()
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub

    Private Sub cmdBuscar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBuscar.Click
        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            If intTipoReciboCaja = 2 Then
                VistaPrevia()
            Else
                Extraer()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub cmdiLimpiar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiLimpiar.Click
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
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub cmdiSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub

    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            Dim objParametroEmpresa As SEParametroEmpresa = Nothing
            'If Year(DateTimePicker1.Value) = Year(Now) And Month(DateTimePicker1.Value) = Month(Now) Then
            'Else
            '    MsgBox("El recibo a anular no está en el mes.  No es permitido anularlo.", MsgBoxStyle.Critical, "Recibo Inválido")
            '    Exit Sub
            'End If
            objParametroEmpresa = RNParametroEmpresa.ObtieneParametroEmpreaEN()

            If objParametroEmpresa IsNot Nothing Then
                If objParametroEmpresa.IndicaAnulaReciboMesAnterior = 0 Then
                    If Year(DateTimePicker1.Value) = Year(Now) And Month(DateTimePicker1.Value) = Month(Now) Then
                    Else
                        MsgBox("El recibo a anular no está en el mes.  No es permitido anularlo.", MsgBoxStyle.Critical, "Recibo Inválido")
                        Exit Sub
                    End If
                End If
            End If
            Anular()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub

    Private Sub cmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImprimir.Click
        Try
            ImprimirRecibo()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub cmdOK_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
        Try
            intTipoReciboCaja = SUConversiones.ConvierteAInt(Label7.Text)
            Guardar()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub dgvxPagosFacturas_CellBeginEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles dgvxPagosFacturas.CellBeginEdit
        Try
            SaldoAnterior = dgvxPagosFacturas.CurrentCell.Value
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub dgvxPagosFacturas_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dgvxPagosFacturas.KeyPress
        Try
            If e.KeyChar = Keys.Enter.ToString Then
                CalcularMontosGrid()
            ElseIf e.KeyChar = Keys.Tab.ToString Then
                CalcularMontosGrid()
            End If

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub

    Private Sub dgvxPagosFacturas_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgvxPagosFacturas.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                CalcularMontosGrid()
            ElseIf e.KeyCode = Keys.Tab Then
                CalcularMontosGrid()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub

    Private Sub dgvxPagosFacturas_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvxPagosFacturas.CellEndEdit
        Try
            CalcularMontosGrid()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try

    End Sub

    Private Sub TextBox12_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox12.Leave
        Try
            If TextBox12.Text.Trim().Length > 0 Then
                If IsNumeric(TextBox12.Text) = False Then
                    MsgBox("Tiene que ingresar valor númerico a acreditarle al cliente.", MsgBoxStyle.Critical, "Error de Datos")
                    TextBox12.Focus()
                    Exit Sub
                End If
                dblMontoReciboNTDNTC = ConvierteADouble(TextBox12.Text)
                TextBox12.Text = Format(ConvierteADouble(dblMontoReciboNTDNTC), "#,##0.#0")
                RichTextBox1.Focus()
                dblMontoRecibo = ConvierteADouble(TextBox12.Text)
                If dgvxPagosFacturas.Rows.Count >= 1 Then
                    For intIncr = 0 To dgvxPagosFacturas.Rows.Count - 1
                        dblMontoRecibo = dblMontoRecibo - ConvierteADouble(dgvxPagosFacturas.Rows(intIncr).Cells("Monto").Value)
                    Next intIncr
                    Label15.Text = Format(dblMontoRecibo, "#,##0.#0")
                    If ConvierteADouble(Label15.Text) < 0 Then
                        Label15.ForeColor = System.Drawing.Color.Red
                    Else
                        Label15.ForeColor = System.Drawing.Color.Black
                    End If
                End If

            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            'Throw ex
            MsgBox("Error: ", MsgBoxStyle.Critical, "Notas de credito")
        End Try
    End Sub
End Class
