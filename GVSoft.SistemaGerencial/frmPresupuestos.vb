Imports System.Data.SqlClient

Public Class frmPresupuestos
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
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents MSFlexGrid2 As AxMSFlexGridLib.AxMSFlexGrid
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents StatusBar1 As System.Windows.Forms.StatusBar
    Friend WithEvents StatusBarPanel1 As System.Windows.Forms.StatusBarPanel
    Friend WithEvents StatusBarPanel2 As System.Windows.Forms.StatusBarPanel
    Friend WithEvents ToolBar1 As System.Windows.Forms.ToolBar
    Friend WithEvents ToolBarButton1 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton2 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton3 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton4 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton7 As System.Windows.Forms.ToolBarButton
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem10 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem11 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem13 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem14 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem12 As System.Windows.Forms.MenuItem
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents cntmnuPresupuesto As System.Windows.Forms.ContextMenu
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmPresupuestos))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.TextBox7 = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.TextBox6 = New System.Windows.Forms.TextBox
        Me.TextBox2 = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.TextBox4 = New System.Windows.Forms.TextBox
        Me.TextBox5 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.TextBox3 = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.MSFlexGrid2 = New AxMSFlexGridLib.AxMSFlexGrid
        Me.cntmnuPresupuesto = New System.Windows.Forms.ContextMenu
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.StatusBar1 = New System.Windows.Forms.StatusBar
        Me.StatusBarPanel1 = New System.Windows.Forms.StatusBarPanel
        Me.StatusBarPanel2 = New System.Windows.Forms.StatusBarPanel
        Me.ToolBar1 = New System.Windows.Forms.ToolBar
        Me.ToolBarButton1 = New System.Windows.Forms.ToolBarButton
        Me.ToolBarButton2 = New System.Windows.Forms.ToolBarButton
        Me.ToolBarButton3 = New System.Windows.Forms.ToolBarButton
        Me.ToolBarButton4 = New System.Windows.Forms.ToolBarButton
        Me.ToolBarButton7 = New System.Windows.Forms.ToolBarButton
        Me.MainMenu1 = New System.Windows.Forms.MainMenu
        Me.MenuItem1 = New System.Windows.Forms.MenuItem
        Me.MenuItem2 = New System.Windows.Forms.MenuItem
        Me.MenuItem3 = New System.Windows.Forms.MenuItem
        Me.MenuItem4 = New System.Windows.Forms.MenuItem
        Me.MenuItem10 = New System.Windows.Forms.MenuItem
        Me.MenuItem11 = New System.Windows.Forms.MenuItem
        Me.MenuItem13 = New System.Windows.Forms.MenuItem
        Me.MenuItem14 = New System.Windows.Forms.MenuItem
        Me.MenuItem12 = New System.Windows.Forms.MenuItem
        Me.Label15 = New System.Windows.Forms.Label
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.MSFlexGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StatusBarPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StatusBarPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TextBox7)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.TextBox6)
        Me.GroupBox2.Controls.Add(Me.TextBox2)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.TextBox1)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.TextBox4)
        Me.GroupBox2.Controls.Add(Me.TextBox5)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.TextBox3)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 56)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(728, 88)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Datos del Presupuesto"
        '
        'TextBox7
        '
        Me.TextBox7.Location = New System.Drawing.Point(664, 56)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(56, 20)
        Me.TextBox7.TabIndex = 13
        Me.TextBox7.Tag = "Precio del producto"
        Me.TextBox7.Text = "0.00"
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(624, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 16)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "Precio"
        '
        'TextBox6
        '
        Me.TextBox6.Location = New System.Drawing.Point(144, 24)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(8, 20)
        Me.TextBox6.TabIndex = 11
        Me.TextBox6.Text = ""
        Me.TextBox6.Visible = False
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(216, 24)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(400, 20)
        Me.TextBox2.TabIndex = 1
        Me.TextBox2.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(160, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 16)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Nombre"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(72, 24)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(72, 20)
        Me.TextBox1.TabIndex = 0
        Me.TextBox1.Tag = "Vendedor a ingresarle su presupuesto"
        Me.TextBox1.Text = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Vendedor"
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(64, 56)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(76, 20)
        Me.TextBox4.TabIndex = 4
        Me.TextBox4.Tag = "Código del producto"
        Me.TextBox4.Text = ""
        '
        'TextBox5
        '
        Me.TextBox5.Location = New System.Drawing.Point(144, 56)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.ReadOnly = True
        Me.TextBox5.Size = New System.Drawing.Size(464, 20)
        Me.TextBox5.TabIndex = 5
        Me.TextBox5.Text = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 56)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 16)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Producto"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(664, 24)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(56, 20)
        Me.TextBox3.TabIndex = 2
        Me.TextBox3.Tag = "Año del presupuesto"
        Me.TextBox3.Text = ""
        Me.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(632, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Año"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.MSFlexGrid2)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(0, 152)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(728, 208)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        '
        'MSFlexGrid2
        '
        Me.MSFlexGrid2.ContainingControl = Me
        Me.MSFlexGrid2.Location = New System.Drawing.Point(8, 16)
        Me.MSFlexGrid2.Name = "MSFlexGrid2"
        Me.MSFlexGrid2.OcxState = CType(resources.GetObject("MSFlexGrid2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.MSFlexGrid2.Size = New System.Drawing.Size(712, 184)
        Me.MSFlexGrid2.TabIndex = 0
        Me.MSFlexGrid2.TabStop = False
        '
        'Timer1
        '
        '
        'ImageList1
        '
        Me.ImageList1.ImageSize = New System.Drawing.Size(31, 31)
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'StatusBar1
        '
        Me.StatusBar1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusBar1.Location = New System.Drawing.Point(0, 377)
        Me.StatusBar1.Name = "StatusBar1"
        Me.StatusBar1.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.StatusBarPanel1, Me.StatusBarPanel2})
        Me.StatusBar1.ShowPanels = True
        Me.StatusBar1.Size = New System.Drawing.Size(736, 24)
        Me.StatusBar1.SizingGrip = False
        Me.StatusBar1.TabIndex = 17
        Me.StatusBar1.Text = "StatusBar1"
        '
        'StatusBarPanel1
        '
        Me.StatusBarPanel1.Text = "StatusBarPanel1"
        '
        'StatusBarPanel2
        '
        Me.StatusBarPanel2.Text = "StatusBarPanel2"
        Me.StatusBarPanel2.Width = 630
        '
        'ToolBar1
        '
        Me.ToolBar1.Buttons.AddRange(New System.Windows.Forms.ToolBarButton() {Me.ToolBarButton1, Me.ToolBarButton2, Me.ToolBarButton3, Me.ToolBarButton4, Me.ToolBarButton7})
        Me.ToolBar1.ButtonSize = New System.Drawing.Size(40, 50)
        Me.ToolBar1.DropDownArrows = True
        Me.ToolBar1.ImageList = Me.ImageList1
        Me.ToolBar1.Location = New System.Drawing.Point(0, 0)
        Me.ToolBar1.Name = "ToolBar1"
        Me.ToolBar1.ShowToolTips = True
        Me.ToolBar1.Size = New System.Drawing.Size(736, 56)
        Me.ToolBar1.TabIndex = 18
        '
        'ToolBarButton1
        '
        Me.ToolBarButton1.ImageIndex = 0
        Me.ToolBarButton1.Text = "<F3>"
        Me.ToolBarButton1.ToolTipText = "Guardar Registro"
        '
        'ToolBarButton2
        '
        Me.ToolBarButton2.ImageIndex = 1
        Me.ToolBarButton2.Text = "<F4>"
        Me.ToolBarButton2.ToolTipText = "Cancelar/Limpiar"
        '
        'ToolBarButton3
        '
        Me.ToolBarButton3.ImageIndex = 2
        Me.ToolBarButton3.Text = "<F4>"
        Me.ToolBarButton3.ToolTipText = "Limpiar"
        Me.ToolBarButton3.Visible = False
        '
        'ToolBarButton4
        '
        Me.ToolBarButton4.DropDownMenu = Me.cntmnuPresupuesto
        Me.ToolBarButton4.ImageIndex = 3
        Me.ToolBarButton4.Style = System.Windows.Forms.ToolBarButtonStyle.DropDownButton
        Me.ToolBarButton4.ToolTipText = "Registros"
        '
        'ToolBarButton7
        '
        Me.ToolBarButton7.ImageIndex = 6
        Me.ToolBarButton7.Text = "<ESC>"
        Me.ToolBarButton7.ToolTipText = "Salir"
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
        Me.MenuItem4.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem10})
        Me.MenuItem4.Text = "Registros"
        '
        'MenuItem10
        '
        Me.MenuItem10.Index = 0
        Me.MenuItem10.Text = "Igual"
        '
        'MenuItem11
        '
        Me.MenuItem11.Index = 4
        Me.MenuItem11.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem13, Me.MenuItem14})
        Me.MenuItem11.Text = "Listados"
        '
        'MenuItem13
        '
        Me.MenuItem13.Index = 0
        Me.MenuItem13.Text = "Vendedores"
        '
        'MenuItem14
        '
        Me.MenuItem14.Index = 1
        Me.MenuItem14.Text = "Productos"
        '
        'MenuItem12
        '
        Me.MenuItem12.Index = 5
        Me.MenuItem12.Text = "Salir"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(266, 360)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(205, 18)
        Me.Label15.TabIndex = 62
        Me.Label15.Text = "PRESIONE <F5> PARA AYUDA"
        '
        'frmPresupuestos
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(736, 401)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.StatusBar1)
        Me.Controls.Add(Me.ToolBar1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmPresupuestos"
        Me.Text = "frmPresupuestos"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.MSFlexGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StatusBarPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StatusBarPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim dblSumaCant As Double
    Dim dblSumaValor As Double
    Dim dblPrecio As Double

    Private Sub frmPresupuestos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        Limpiar()
        CreateMyContextMenu()

    End Sub

    Private Sub frmPresupuestos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.F3 Then
            Guardar()
        ElseIf e.KeyCode = Keys.F4 Then
            Limpiar()
        ElseIf e.KeyCode = Keys.F5 Then
            If Label15.Visible = True Then
                Dim frmNew As New frmListadoAyuda
                Timer1.Interval = 200
                Timer1.Enabled = True
                frmNew.ShowDialog()
            End If
        End If

    End Sub

    Sub Limpiar()

        MSFlexGrid2.Clear()
        MSFlexGrid2.Rows = 1
        MSFlexGrid2.FormatString = "código      |<descripción                                                          |>precio          |>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              ||>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              "
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = Format(Now, "yyyy")
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = "0"
        TextBox7.Text = ""
        TextBox1.Focus()

    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown, TextBox3.KeyDown, TextBox4.KeyDown, TextBox7.KeyDown

        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
            Select Case sender.name.ToString
                Case "TextBox1"
                    If UbicarVendedor(TextBox1.Text) = False Then
                        MsgBox("Código de vendedor no es válido.  Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                        TextBox1.Text = ""
                        TextBox1.Focus()
                        Exit Sub
                    End If
                    TextBox3.Focus()
                Case "TextBox3" : TextBox4.Focus() : UbicarRegistro()
                Case "TextBox4" : TextBox7.Focus()
                    If TextBox5.Text = "" Then
                        If UbicarProducto(TextBox4.Text, 0) = False Then
                            MsgBox("Código de producto no es válido.  Verifique.", MsgBoxStyle.Critical, "Error de Dato")
                            TextBox4.Text = ""
                            TextBox4.Focus()
                            Exit Sub
                        End If
                    End If
                Case "TextBox7"
                    If IsNumeric(TextBox7.Text) = False Then
                        MsgBox("El precio debe ser de valor numerico.", MsgBoxStyle.Critical, "Error al Digitar Precio")
                        TextBox7.Text = "0.00"
                        TextBox7.Focus()
                        Exit Sub
                    Else
                        MSFlexGrid2.Rows = MSFlexGrid2.Rows + 1
                        MSFlexGrid2.Row = MSFlexGrid2.Rows - 1
                        MSFlexGrid2.Col = 0
                        MSFlexGrid2.Text = TextBox4.Text
                        MSFlexGrid2.Col = 1
                        MSFlexGrid2.Text = TextBox5.Text
                        MSFlexGrid2.Col = 2
                        MSFlexGrid2.Text = TextBox7.Text
                        MSFlexGrid2.Col = 3
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 4
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 5
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 6
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 7
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 8
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 9
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 10
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 11
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 12
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 13
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 14
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 15
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 16
                        MSFlexGrid2.Text = lngRegistro
                        MSFlexGrid2.Col = 17
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 18
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 19
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 20
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 21
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 22
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 23
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 24
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 25
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 26
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 27
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 28
                        MSFlexGrid2.Text = 0
                        MSFlexGrid2.Col = 29
                        MSFlexGrid2.Text = 0
                        TextBox4.Text = ""
                        TextBox5.Text = ""
                        TextBox7.Text = "0.00"
                        lngRegistro = 0
                        MSFlexGrid2.Focus()
                        MSFlexGrid2.Row = MSFlexGrid2.Rows - 1
                        MSFlexGrid2.Col = 3
                    End If
            End Select
        End If

    End Sub

    Sub CreateMyContextMenu()

        Dim cntmenuItem1 As New MenuItem

        cntmenuItem1.Text = "Igual"

        cntmnuPresupuesto.MenuItems.Add(cntmenuItem1)

        AddHandler cntmenuItem1.Click, AddressOf cntmenuItem_Click

    End Sub

    Private Sub cntmenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)

        UbicarRegistro()

    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.GotFocus, TextBox3.GotFocus, TextBox4.GotFocus, TextBox7.GotFocus

        MenuItem11.Visible = False
        MenuItem13.Visible = False
        MenuItem14.Visible = False
        Label15.Visible = False
        intListadoAyuda = 0
        If sender.name = "TextBox1" Then
            MenuItem11.Visible = True
            MenuItem13.Visible = True
            Label15.Visible = True
            intListadoAyuda = 1
            StatusBar1.Panels.Item(0).Text = "Vendedor"
        ElseIf sender.name = "TextBox3" Then
            StatusBar1.Panels.Item(0).Text = "Año"
        ElseIf sender.name = "TextBox4" Then
            MenuItem11.Visible = True
            MenuItem14.Visible = True
            Label15.Visible = True
            intListadoAyuda = 3
            StatusBar1.Panels.Item(0).Text = "Producto"
        ElseIf sender.name = "TextBox3" Then
            StatusBar1.Panels.Item(0).Text = "Precio"
        End If
        StatusBar1.Panels.Item(1).Text = sender.tag

    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click, MenuItem2.Click, MenuItem3.Click, MenuItem4.Click, MenuItem10.Click, MenuItem12.Click, MenuItem13.Click, MenuItem14.Click

        Select Case sender.text.ToString
            Case "Guardar"
                If MSFlexGrid2.Rows <= 1 Then
                    Exit Sub
                End If
                Guardar()
            Case "Cancelar", "Limpiar" : Limpiar()
            Case "Vendedores" : intListadoAyuda = 1
            Case "Productos" : intListadoAyuda = 3
            Case "Igual"
                UbicarRegistro()
            Case "Salir" : Me.Close()
        End Select
        If intListadoAyuda = 1 Or intListadoAyuda = 3 Then
            Dim frmNew As New frmListadoAyuda
            Timer1.Interval = 200
            Timer1.Enabled = True
            frmNew.ShowDialog()
        End If

    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs) Handles ToolBar1.ButtonClick

        Select Case ToolBar1.Buttons.IndexOf(e.Button)
            Case 0
                If MSFlexGrid2.Rows <= 1 Then
                    Exit Sub
                End If
                Guardar()
            Case 1, 2
                Limpiar()
            Case 3
                UbicarRegistro()
            Case 4
                Me.Close()
        End Select

    End Sub

    Sub Guardar()
        Me.Cursor = Cursors.WaitCursor
        Dim cmdTmp As New SqlCommand("sp_IngPresupuestos", cnnAgro2K)
        Dim prmTmp01 As New SqlParameter
        Dim prmTmp02 As New SqlParameter
        Dim prmTmp03 As New SqlParameter
        Dim prmTmp04 As New SqlParameter
        Dim prmTmp05 As New SqlParameter
        Dim prmTmp06 As New SqlParameter
        Dim prmTmp07 As New SqlParameter
        Dim prmTmp08 As New SqlParameter
        Dim prmTmp09 As New SqlParameter
        Dim prmTmp10 As New SqlParameter
        Dim prmTmp11 As New SqlParameter
        Dim prmTmp12 As New SqlParameter
        Dim prmTmp13 As New SqlParameter
        Dim prmTmp14 As New SqlParameter
        Dim prmTmp15 As New SqlParameter
        Dim prmTmp16 As New SqlParameter
        Dim prmTmp17 As New SqlParameter

        With prmTmp01
            .ParameterName = "@intYears"
            .SqlDbType = SqlDbType.SmallInt
            .Value = CInt(TextBox3.Text)
        End With
        With prmTmp02
            .ParameterName = "@lngVendRegistro"
            .SqlDbType = SqlDbType.TinyInt
            .Value = CLng(TextBox6.Text)
        End With
        With prmTmp03
            .ParameterName = "@lngProdRegistro"
            .SqlDbType = SqlDbType.SmallInt
            .Value = 0
        End With
        With prmTmp04
            .ParameterName = "@intAccion"
            .SqlDbType = SqlDbType.TinyInt
            .Value = 1
        End With
        With prmTmp05
            .ParameterName = "@dblMes01"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp06
            .ParameterName = "@dblMes02"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp07
            .ParameterName = "@dblMes03"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp08
            .ParameterName = "@dblMes04"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp09
            .ParameterName = "@dblMes05"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp10
            .ParameterName = "@dblMes06"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp11
            .ParameterName = "@dblMes07"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp12
            .ParameterName = "@dblMes08"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp13
            .ParameterName = "@dblMes09"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp14
            .ParameterName = "@dblMes10"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp15
            .ParameterName = "@dblMes11"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp16
            .ParameterName = "@dblMes12"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp17
            .ParameterName = "@dblPrecio"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With cmdTmp
            .Parameters.Add(prmTmp01)
            .Parameters.Add(prmTmp02)
            .Parameters.Add(prmTmp03)
            .Parameters.Add(prmTmp04)
            .Parameters.Add(prmTmp05)
            .Parameters.Add(prmTmp06)
            .Parameters.Add(prmTmp07)
            .Parameters.Add(prmTmp08)
            .Parameters.Add(prmTmp09)
            .Parameters.Add(prmTmp10)
            .Parameters.Add(prmTmp11)
            .Parameters.Add(prmTmp12)
            .Parameters.Add(prmTmp13)
            .Parameters.Add(prmTmp14)
            .Parameters.Add(prmTmp15)
            .Parameters.Add(prmTmp16)
            .Parameters.Add(prmTmp17)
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

        intResp = 0
        dtrAgro2K = cmdTmp.ExecuteReader
        While dtrAgro2K.Read
            intResp = MsgBox("Ya Existe Este Registro, ¿Desea Actualizarlo?", MsgBoxStyle.Information + MsgBoxStyle.YesNo)
            Exit While
        End While
        dtrAgro2K.Close()
        If intResp = 7 Then
            dtrAgro2K.Close()
            cmdTmp.Connection.Close()
            cnnAgro2K.Close()
            Me.Cursor = Cursors.Default
            Exit Sub
        End If
        cmdTmp.Parameters(3).Value = 2
        Try
            cmdTmp.ExecuteNonQuery()
        Catch exc As Exception
            MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
            Me.Cursor = Cursors.Default
            dtrAgro2K.Close()
            cmdTmp.Connection.Close()
            cnnAgro2K.Close()
            Exit Sub
        End Try
        cmdTmp.Parameters(3).Value = 3

        MSFlexGrid2.Col = 1
        For intIncr = 1 To MSFlexGrid2.Rows - 1
            MSFlexGrid2.Row = intIncr
            MSFlexGrid2.Col = 16
            cmdTmp.Parameters(2).Value = CLng(MSFlexGrid2.Text)
            MSFlexGrid2.Col = 3
            cmdTmp.Parameters(4).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 4
            cmdTmp.Parameters(5).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 5
            cmdTmp.Parameters(6).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 6
            cmdTmp.Parameters(7).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 7
            cmdTmp.Parameters(8).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 8
            cmdTmp.Parameters(9).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 9
            cmdTmp.Parameters(10).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 10
            cmdTmp.Parameters(11).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 11
            cmdTmp.Parameters(12).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 12
            cmdTmp.Parameters(13).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 13
            cmdTmp.Parameters(14).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 14
            cmdTmp.Parameters(15).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            MSFlexGrid2.Col = 2
            cmdTmp.Parameters(16).Value = Format(CDbl(MSFlexGrid2.Text), "###0.#0")
            Try
                cmdTmp.ExecuteNonQuery()
            Catch exc As Exception
                MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
                Me.Cursor = Cursors.Default
                dtrAgro2K.Close()
                cmdTmp.Connection.Close()
                cnnAgro2K.Close()
                Exit Sub
            End Try
        Next intIncr
        dtrAgro2K.Close()
        cmdTmp.Connection.Close()
        cnnAgro2K.Close()
        MsgBox("Registro Ingresado/Actualizado", MsgBoxStyle.Information, "Aplicación Satisfactoria")
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        If blnUbicar = True Then
            blnUbicar = False
            Timer1.Enabled = False
            If strUbicar <> "" Then
                Select Case intListadoAyuda
                    Case 1 : TextBox1.Text = strUbicar : UbicarVendedor(TextBox1.Text) : TextBox3.Focus()
                    Case 3 : TextBox4.Text = strUbicar : UbicarProducto(TextBox4.Text, 0)
                End Select
            End If
        End If

    End Sub

    Function UbicarVendedor(ByVal strDato As String) As Boolean

        strQuery = ""
        strQuery = "Select Codigo, Nombre, Registro from prm_Vendedores Where Codigo = '" & TextBox1.Text & "' AND Estado = 0"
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
        TextBox6.Text = "0"
        While dtrAgro2K.Read
            TextBox1.Text = dtrAgro2K.GetValue(0)
            TextBox2.Text = dtrAgro2K.GetValue(1)
            TextBox6.Text = dtrAgro2K.GetValue(2)
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()
        If TextBox6.Text = "0" Then
            UbicarVendedor = False
            Exit Function
        End If
        UbicarVendedor = True

    End Function

    Function UbicarProducto(ByVal strDato As String, ByVal intDato As Integer) As Boolean

        lngRegistro = 0
        strQuery = ""
        If intDato = 0 Then
            strQuery = "Select Codigo, Descripcion, Registro, PVPC from prm_Productos P Where Codigo = '" & strDato & "'"
        ElseIf intDato = 1 Then
            strQuery = "Select Codigo, Descripcion, Registro, PVPC from prm_Productos P Where Registro = " & strDato & ""
        End If
        If cnnAgro2KTmp.State = ConnectionState.Open Then
            cnnAgro2KTmp.Close()
        End If
        cnnAgro2KTmp.Open()
        cmdAgro2KTmp.Connection = cnnAgro2KTmp
        cmdAgro2KTmp.CommandText = strQuery
        dtrAgro2KTmp = cmdAgro2KTmp.ExecuteReader
        While dtrAgro2KTmp.Read
            If intDato = 0 Then
                TextBox4.Text = dtrAgro2KTmp.GetValue(0)
                TextBox5.Text = dtrAgro2KTmp.GetValue(1)
                lngRegistro = dtrAgro2KTmp.GetValue(2)
                TextBox7.Text = dtrAgro2KTmp.GetValue(3)
            ElseIf intDato = 1 Then
                MSFlexGrid2.Col = 0
                MSFlexGrid2.Text = dtrAgro2KTmp.GetValue(0)
                MSFlexGrid2.Col = 1
                MSFlexGrid2.Text = dtrAgro2KTmp.GetValue(1)
            End If
        End While
        dtrAgro2KTmp.Close()
        cmdAgro2KTmp.Connection.Close()
        cnnAgro2KTmp.Close()
        If lngRegistro = 0 Then
            UbicarProducto = False
            Exit Function
        End If
        UbicarProducto = True

    End Function

    Sub UbicarRegistro()
        Me.Cursor = Cursors.WaitCursor
        Dim cmdTmp As New SqlCommand("sp_IngPresupuestos", cnnAgro2K)
        Dim prmTmp01 As New SqlParameter
        Dim prmTmp02 As New SqlParameter
        Dim prmTmp03 As New SqlParameter
        Dim prmTmp04 As New SqlParameter
        Dim prmTmp05 As New SqlParameter
        Dim prmTmp06 As New SqlParameter
        Dim prmTmp07 As New SqlParameter
        Dim prmTmp08 As New SqlParameter
        Dim prmTmp09 As New SqlParameter
        Dim prmTmp10 As New SqlParameter
        Dim prmTmp11 As New SqlParameter
        Dim prmTmp12 As New SqlParameter
        Dim prmTmp13 As New SqlParameter
        Dim prmTmp14 As New SqlParameter
        Dim prmTmp15 As New SqlParameter
        Dim prmTmp16 As New SqlParameter
        Dim prmTmp17 As New SqlParameter

        With prmTmp01
            .ParameterName = "@intYears"
            .SqlDbType = SqlDbType.Int
            .Value = TextBox3.Text
        End With
        With prmTmp02
            .ParameterName = "@lngVendRegistro"
            .SqlDbType = SqlDbType.BigInt
            .Value = TextBox6.Text
        End With
        With prmTmp03
            .ParameterName = "@lngProdRegistro"
            .SqlDbType = SqlDbType.BigInt
            .Value = 0
        End With
        With prmTmp04
            .ParameterName = "@intAccion"
            .SqlDbType = SqlDbType.TinyInt
            .Value = 0
        End With
        With prmTmp05
            .ParameterName = "@dblMes01"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp06
            .ParameterName = "@dblMes02"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp07
            .ParameterName = "@dblMes03"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp08
            .ParameterName = "@dblMes04"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp09
            .ParameterName = "@dblMes05"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp10
            .ParameterName = "@dblMes06"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp11
            .ParameterName = "@dblMes07"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp12
            .ParameterName = "@dblMes08"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp13
            .ParameterName = "@dblMes09"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp14
            .ParameterName = "@dblMes10"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp15
            .ParameterName = "@dblMes11"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp16
            .ParameterName = "@dblMes12"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With prmTmp17
            .ParameterName = "@dblPrecio"
            .SqlDbType = SqlDbType.Decimal
            .Value = 0
        End With
        With cmdTmp
            .Parameters.Add(prmTmp01)
            .Parameters.Add(prmTmp02)
            .Parameters.Add(prmTmp03)
            .Parameters.Add(prmTmp04)
            .Parameters.Add(prmTmp05)
            .Parameters.Add(prmTmp06)
            .Parameters.Add(prmTmp07)
            .Parameters.Add(prmTmp08)
            .Parameters.Add(prmTmp09)
            .Parameters.Add(prmTmp10)
            .Parameters.Add(prmTmp11)
            .Parameters.Add(prmTmp12)
            .Parameters.Add(prmTmp13)
            .Parameters.Add(prmTmp14)
            .Parameters.Add(prmTmp15)
            .Parameters.Add(prmTmp16)
            .Parameters.Add(prmTmp17)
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

        intResp = 0
        MSFlexGrid2.Clear()
        MSFlexGrid2.Rows = 1
        MSFlexGrid2.FormatString = "código      |<descripción                                                          |>precio          |>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              ||>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              "
        dtrAgro2K = cmdTmp.ExecuteReader
        While dtrAgro2K.Read
            intResp = 1
            MSFlexGrid2.Rows = MSFlexGrid2.Rows + 1
            MSFlexGrid2.Row = MSFlexGrid2.Rows - 1
            UbicarProducto(dtrAgro2K.GetValue(2), 1)
            MSFlexGrid2.Col = 2
            MSFlexGrid2.Text = dtrAgro2K.GetValue(3)
            MSFlexGrid2.Col = 3
            MSFlexGrid2.Text = dtrAgro2K.GetValue(4)
            MSFlexGrid2.Col = 4
            MSFlexGrid2.Text = dtrAgro2K.GetValue(5)
            MSFlexGrid2.Col = 5
            MSFlexGrid2.Text = dtrAgro2K.GetValue(6)
            MSFlexGrid2.Col = 6
            MSFlexGrid2.Text = dtrAgro2K.GetValue(7)
            MSFlexGrid2.Col = 7
            MSFlexGrid2.Text = dtrAgro2K.GetValue(8)
            MSFlexGrid2.Col = 8
            MSFlexGrid2.Text = dtrAgro2K.GetValue(9)
            MSFlexGrid2.Col = 9
            MSFlexGrid2.Text = dtrAgro2K.GetValue(10)
            MSFlexGrid2.Col = 10
            MSFlexGrid2.Text = dtrAgro2K.GetValue(11)
            MSFlexGrid2.Col = 11
            MSFlexGrid2.Text = dtrAgro2K.GetValue(12)
            MSFlexGrid2.Col = 12
            MSFlexGrid2.Text = dtrAgro2K.GetValue(13)
            MSFlexGrid2.Col = 13
            MSFlexGrid2.Text = dtrAgro2K.GetValue(14)
            MSFlexGrid2.Col = 14
            MSFlexGrid2.Text = dtrAgro2K.GetValue(15)
            MSFlexGrid2.Col = 16
            MSFlexGrid2.Text = dtrAgro2K.GetValue(2)
            SumarCeldas()
        End While
        dtrAgro2K.Close()
        If intResp = 0 Then
            MsgBox("No existe un registro para este vendedor en la tabla", MsgBoxStyle.Information, "Extracción de Registro")
        End If
        dtrAgro2K.Close()
        cmdTmp.Connection.Close()
        cnnAgro2K.Close()
        Me.Cursor = Cursors.Default
        If MSFlexGrid2.Rows > 1 Then
            MSFlexGrid2.Row = 1
            MSFlexGrid2.Col = 3
            MSFlexGrid2.Focus()
        End If

    End Sub

    Sub SumarCeldas()

        Dim dblCantCelda As Double

        dblSumaCant = 0
        dblSumaValor = 0
        dblCantCelda = 0
        dblPrecio = 0
        MSFlexGrid2.Col = 2
        dblPrecio = Format(CDbl(MSFlexGrid2.Text), "###,##0.#0")
        For intIncr = 17 To 28
            MSFlexGrid2.Col = intIncr
            MSFlexGrid2.Text = "0.00"
        Next intIncr
        For intIncr = 3 To 14
            MSFlexGrid2.Col = intIncr
            dblCantCelda = CDbl(MSFlexGrid2.Text)
            dblSumaCant = dblSumaCant + dblCantCelda
            MSFlexGrid2.Col = MSFlexGrid2.Col + 14
            MSFlexGrid2.Text = Format(CDbl(dblPrecio) * CDbl(dblCantCelda), "###,##0.#0")
            dblSumaValor = dblSumaValor + CDbl(MSFlexGrid2.Text)
        Next intIncr
        MSFlexGrid2.Col = 15
        MSFlexGrid2.Text = Format(CDbl(dblSumaCant), "###,##0.#0")
        MSFlexGrid2.Col = 29
        MSFlexGrid2.Text = Format(CDbl(dblSumaValor), "###,##0.#0")

    End Sub

    Private Sub MSFlexGrid2_DblClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles MSFlexGrid2.DblClick

        Dim strValor As String

        If MSFlexGrid2.Col <= 1 And MSFlexGrid2.Rows >= 2 Then
            intResp = 0
            intResp = MsgBox("¿Está Seguro de Eliminar el Registro?", MsgBoxStyle.YesNo + MsgBoxStyle.Information, "Eliminación de Registros")
            If intResp = 6 Then
                If MSFlexGrid2.Rows <= 2 Then
                    MSFlexGrid2.Clear()
                    MSFlexGrid2.Rows = 1
                    MSFlexGrid2.FormatString = "código      |<descripción                                                          |>precio          |>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              ||>enero              |>febrero            |>marzo              |>abril              |>mayo               |>junio              |>julio              |>agosto             |>septiembre         |>octubre            |>noviembre          |>diciembre          |>Total              "
                Else
                    MSFlexGrid2.RemoveItem(MSFlexGrid2.Row)
                End If
            End If
        ElseIf MSFlexGrid2.Col >= 3 And MSFlexGrid2.Col <= 14 Then
            strValor = 0
            strValor = InputBox("Ingrese el Nuevo Valor", "Valores del Presupuesto")
            If Trim(strValor) = "" Then
                Exit Sub
            End If
            If IsNumeric(strValor) = False Then
                Exit Sub
            End If
            If IsNumeric(strValor) = True Then
                MSFlexGrid2.Text = Format(CDbl(strValor), "###,##0.#0")
                SumarCeldas()
            End If
        End If

    End Sub

    Private Sub MSFlexGrid2_KeyDownEvent(ByVal sender As Object, ByVal e As AxMSFlexGridLib.DMSFlexGridEvents_KeyDownEvent) Handles MSFlexGrid2.KeyDownEvent

        If e.keyCode = Keys.Enter Then
            Dim strValor As String
            Dim intColumn As Integer

            If MSFlexGrid2.Col >= 3 And MSFlexGrid2.Col <= 14 Then
                intColumn = 0
                strValor = 0
                intColumn = MSFlexGrid2.Col
                strValor = InputBox("Ingrese el Nuevo Valor", "Valores del Presupuesto")
                MSFlexGrid2.Focus()
                If Trim(strValor) = "" Then
                    Exit Sub
                End If
                If IsNumeric(strValor) = False Then
                    Exit Sub
                End If
                If IsNumeric(strValor) = True Then
                    MSFlexGrid2.Text = Format(CDbl(strValor), "###,##0.#0")
                    SumarCeldas()
                End If
                MSFlexGrid2.Col = intColumn + 1
            End If
        End If

    End Sub

End Class
