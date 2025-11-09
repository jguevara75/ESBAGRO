Imports System.Data.SqlClient
Imports System.Text
Imports DevComponents.DotNetBar.Controls
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades
Imports GVSoft.SistemaGerencial.Entidades
Public Class frmListadoAyuda
    Inherits DevComponents.DotNetBar.Office2007Form
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreSeguridad As String = "frmListadoAyuda"
    Private Shared gdtListadoAyuda As DataTable = Nothing
    'Inherits System.Windows.Forms.Form
    Dim lnTipoBusqueda As Integer = 0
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
    'Friend WithEvents MSFlexGrid2 As AxMSFlexGridLib.AxMSFlexGrid
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ugbBusqueda As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents txtDescripcion As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents UltraGroupBox1 As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents dgvBusqueda As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents txtCodigo As System.Windows.Forms.TextBox

    'Propiedades para grid
    Friend WithEvents Cantidad As DevComponents.DotNetBar.Controls.DataGridViewIntegerInputColumn
    Friend WithEvents Saldo As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioCostoCOR As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioCostoUSD As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioPublicoCOR As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioPublicoUSD As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioDistribuidorCOR As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents PrecioDistribuidorUSD As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Codigo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Descripcion As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Nombre As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Cuenta As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Unidad As System.Windows.Forms.DataGridViewTextBoxColumn

    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmListadoAyuda))
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtCodigo = New System.Windows.Forms.TextBox
        Me.ugbBusqueda = New Infragistics.Win.Misc.UltraGroupBox
        Me.txtDescripcion = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.UltraGroupBox1 = New Infragistics.Win.Misc.UltraGroupBox
        Me.dgvBusqueda = New DevComponents.DotNetBar.Controls.DataGridViewX
        CType(Me.ugbBusqueda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ugbBusqueda.SuspendLayout()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraGroupBox1.SuspendLayout()
        CType(Me.dgvBusqueda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(338, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 54
        Me.Label1.Text = "Código:"
        '
        'txtCodigo
        '
        Me.txtCodigo.Location = New System.Drawing.Point(389, 26)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New System.Drawing.Size(104, 20)
        Me.txtCodigo.TabIndex = 2
        '
        'ugbBusqueda
        '
        Me.ugbBusqueda.BorderStyle = Infragistics.Win.Misc.GroupBoxBorderStyle.Rectangular3D
        Me.ugbBusqueda.Controls.Add(Me.txtDescripcion)
        Me.ugbBusqueda.Controls.Add(Me.Label2)
        Me.ugbBusqueda.Controls.Add(Me.txtCodigo)
        Me.ugbBusqueda.Controls.Add(Me.Label1)
        Me.ugbBusqueda.Dock = System.Windows.Forms.DockStyle.Top
        Me.ugbBusqueda.Location = New System.Drawing.Point(0, 0)
        Me.ugbBusqueda.Name = "ugbBusqueda"
        Me.ugbBusqueda.Size = New System.Drawing.Size(645, 55)
        Me.ugbBusqueda.TabIndex = 56
        Me.ugbBusqueda.Text = "Busqueda"
        Me.ugbBusqueda.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2007
        '
        'txtDescripcion
        '
        Me.txtDescripcion.Location = New System.Drawing.Point(83, 26)
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(248, 20)
        Me.txtDescripcion.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(2, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 16)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "Descripción:"
        '
        'UltraGroupBox1
        '
        Me.UltraGroupBox1.BorderStyle = Infragistics.Win.Misc.GroupBoxBorderStyle.Rectangular3D
        Me.UltraGroupBox1.Controls.Add(Me.dgvBusqueda)
        Me.UltraGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraGroupBox1.Location = New System.Drawing.Point(0, 55)
        Me.UltraGroupBox1.Name = "UltraGroupBox1"
        Me.UltraGroupBox1.Size = New System.Drawing.Size(645, 179)
        Me.UltraGroupBox1.TabIndex = 57
        Me.UltraGroupBox1.Text = "Detalle"
        Me.UltraGroupBox1.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2007
        '
        'dgvBusqueda
        '
        Me.dgvBusqueda.AllowUserToAddRows = False
        Me.dgvBusqueda.AllowUserToDeleteRows = False
        Me.dgvBusqueda.AllowUserToResizeColumns = False
        Me.dgvBusqueda.AllowUserToResizeRows = False
        Me.dgvBusqueda.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvBusqueda.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvBusqueda.BackgroundColor = System.Drawing.SystemColors.ControlLightLight
        Me.dgvBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvBusqueda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvBusqueda.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvBusqueda.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvBusqueda.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.dgvBusqueda.Location = New System.Drawing.Point(3, 20)
        Me.dgvBusqueda.Name = "dgvBusqueda"
        Me.dgvBusqueda.ReadOnly = True
        Me.dgvBusqueda.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders
        Me.dgvBusqueda.Size = New System.Drawing.Size(639, 150)
        Me.dgvBusqueda.TabIndex = 0
        '
        'frmListadoAyuda
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(645, 234)
        Me.Controls.Add(Me.UltraGroupBox1)
        Me.Controls.Add(Me.ugbBusqueda)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmListadoAyuda"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmListadoAyuda"
        CType(Me.ugbBusqueda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ugbBusqueda.ResumeLayout(False)
        Me.ugbBusqueda.PerformLayout()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraGroupBox1.ResumeLayout(False)
        CType(Me.dgvBusqueda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmListadoAyuda_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Limpiar()
        gdtListadoAyuda = Nothing

    End Sub

    Private Sub frmListadoAyuda_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing

        blnUbicar = True

    End Sub

    Private Sub frmListadoAyuda_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

    End Sub

    Sub Limpiar()

        txtCodigo.Text = ""
        txtDescripcion.Text = ""
        'txtCodigo.Focus()
        txtDescripcion.Focus()
        'txtCodigo.SelectAll()
        txtDescripcion.SelectAll()
        strUbicar = ""

    End Sub

    Private Sub IndiicaValorBusqueda()
        If txtCodigo.Text.Trim.Length <= 0 And txtDescripcion.Text.Trim.Length <= 0 Then
            lnTipoBusqueda = 0
        End If
        If txtCodigo.Text.Trim.Length > 0 Then
            lnTipoBusqueda = 1
        End If
        If txtCodigo.Text.Trim.Length <= 0 And txtDescripcion.Text.Trim.Length > 0 Then
            lnTipoBusqueda = 2
        End If
        If txtCodigo.Text.Trim.Length > 0 And txtDescripcion.Text.Trim.Length > 0 Then
            lnTipoBusqueda = 1
        End If
    End Sub

    Sub Iniciar()

        Dim strComando As String = String.Empty
        Dim dtDatosBusqueda As DataTable = Nothing
        Dim cmdTmp As SqlCommand = Nothing
        Dim prmTmp01 As New SqlParameter
        Dim prmTmp02 As New SqlParameter
        Try

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

            strQuery = ""
            txtCodigo.Text = Trim(txtCodigo.Text)
            IndiicaValorBusqueda()
            dtDatosBusqueda = RNBusqueda.ObtieneDatosListadoAyuda(intListadoAyuda, lnTipoBusqueda, txtCodigo.Text, txtDescripcion.Text, lngRegAgencia, lngRegUsuario)
            If dgvBusqueda.RowCount > 0 Then
                dgvBusqueda.Rows.Clear()
            End If
            dgvBusqueda.DataSource = dtDatosBusqueda
            Me.Cursor = System.Windows.Forms.Cursors.Default
            txtDescripcion.Focus()
            txtDescripcion.SelectAll()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)

        End Try
    End Sub

    Private Sub TextBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCodigo.KeyDown

        Try
            If e.KeyCode = Keys.Enter Then
                Iniciar()
                txtDescripcion.Focus()
                txtDescripcion.SelectAll()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

    Private Sub txtDescripcion_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDescripcion.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Iniciar()
                txtDescripcion.Focus()
                txtDescripcion.SelectAll()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

    Private Sub dgvBusqueda_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgvBusqueda.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                If dgvBusqueda.RowCount > 0 Then
                    blnUbicar = True
                    strUbicar = dgvBusqueda.CurrentRow.Cells(0).Value

                    If intListadoAyuda = ENTListadoAyuda.LISTADO_CUENTA_BENEFICIARIOS Then
                        strUbicar02 = dgvBusqueda.CurrentRow.Cells(1).Value
                    End If
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

    Private Sub dgvBusqueda_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgvBusqueda.DoubleClick
        Try
            If dgvBusqueda.RowCount > 0 Then
                blnUbicar = True
                strUbicar = dgvBusqueda.CurrentRow.Cells(0).Value

                If intListadoAyuda = ENTListadoAyuda.LISTADO_CUENTA_BENEFICIARIOS Then
                    strUbicar02 = dgvBusqueda.CurrentRow.Cells(1).Value
                End If
                Me.Close()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

    Private Sub txtCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCodigo.TextChanged
        Dim ldtDatosListadoAyuda As DataTable = Nothing
        Try
            ldtDatosListadoAyuda = Nothing
            ldtDatosListadoAyuda = RNBusqueda.FiltraDatosListadoAyuda(intListadoAyuda, 1, gdtListadoAyuda, txtCodigo.Text)
            dgvBusqueda.DataSource = ldtDatosListadoAyuda
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

    Private Sub txtDescripcion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescripcion.TextChanged
        Dim ldtDatosListadoAyuda As DataTable = Nothing
        Try
            ldtDatosListadoAyuda = Nothing
            ldtDatosListadoAyuda = RNBusqueda.FiltraDatosListadoAyuda(intListadoAyuda, 2, gdtListadoAyuda, txtDescripcion.Text)
            dgvBusqueda.DataSource = ldtDatosListadoAyuda
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreSeguridad
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
        End Try
    End Sub

End Class
