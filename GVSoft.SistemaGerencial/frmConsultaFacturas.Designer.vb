<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmConsultaFacturas
    Inherits DevComponents.DotNetBar.Office2007Form
    'Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConsultaFacturas))
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject5 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject6 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject7 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject8 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.gcvFacturas = New DevExpress.XtraGrid.GridControl()
        Me.gvFacturas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.cmdAnular = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnAnular = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.cmdImpresion = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnImpresion = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.FechaFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.NumeroFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.FechaRegistroF = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.NombreCliente = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.MONEDA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Total = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.estado = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TipoFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.NombreUsuario = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.registro = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.agenregistro = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SubTotal = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.IdMoneda = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ugbFiltros = New Infragistics.Win.Misc.UltraGroupBox()
        Me.cmbCliente = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbTipoFactura = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.deFechaFin = New DevExpress.XtraEditors.DateEdit()
        Me.deFechaInicio = New DevExpress.XtraEditors.DateEdit()
        Me.lbFechaFin = New System.Windows.Forms.Label()
        Me.lbTipoFactura = New System.Windows.Forms.Label()
        Me.lbFechaInicio = New System.Windows.Forms.Label()
        Me.UltraGroupBox1 = New Infragistics.Win.Misc.UltraGroupBox()
        CType(Me.gcvFacturas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvFacturas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAnular, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnImpresion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ugbFiltros, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ugbFiltros.SuspendLayout()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraGroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'gcvFacturas
        '
        Me.gcvFacturas.Location = New System.Drawing.Point(12, 23)
        Me.gcvFacturas.MainView = Me.gvFacturas
        Me.gcvFacturas.Name = "gcvFacturas"
        Me.gcvFacturas.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.btnAnular, Me.btnImpresion})
        Me.gcvFacturas.Size = New System.Drawing.Size(1085, 425)
        Me.gcvFacturas.TabIndex = 0
        Me.gcvFacturas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvFacturas})
        '
        'gvFacturas
        '
        Me.gvFacturas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.cmdAnular, Me.cmdImpresion, Me.FechaFactura, Me.NumeroFactura, Me.FechaRegistroF, Me.NombreCliente, Me.MONEDA, Me.Total, Me.estado, Me.TipoFactura, Me.NombreUsuario, Me.registro, Me.agenregistro, Me.SubTotal, Me.IdMoneda})
        Me.gvFacturas.GridControl = Me.gcvFacturas
        Me.gvFacturas.Name = "gvFacturas"
        Me.gvFacturas.OptionsFind.AlwaysVisible = True
        Me.gvFacturas.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        Me.gvFacturas.OptionsView.ShowGroupPanel = False
        '
        'cmdAnular
        '
        Me.cmdAnular.Caption = "Anular"
        Me.cmdAnular.ColumnEdit = Me.btnAnular
        Me.cmdAnular.Name = "cmdAnular"
        Me.cmdAnular.Width = 60
        '
        'btnAnular
        '
        Me.btnAnular.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        Me.btnAnular.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, True, False, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.btnAnular.Name = "btnAnular"
        Me.btnAnular.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'cmdImpresion
        '
        Me.cmdImpresion.Caption = "Impresión"
        Me.cmdImpresion.ColumnEdit = Me.btnImpresion
        Me.cmdImpresion.Name = "cmdImpresion"
        Me.cmdImpresion.Visible = True
        Me.cmdImpresion.VisibleIndex = 0
        Me.cmdImpresion.Width = 60
        '
        'btnImpresion
        '
        Me.btnImpresion.AutoHeight = False
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.btnImpresion.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, True, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject5, SerializableAppearanceObject6, SerializableAppearanceObject7, SerializableAppearanceObject8, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.btnImpresion.Name = "btnImpresion"
        Me.btnImpresion.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'FechaFactura
        '
        Me.FechaFactura.Caption = "Fecha Factura"
        Me.FechaFactura.FieldName = "FechaFactura"
        Me.FechaFactura.Name = "FechaFactura"
        Me.FechaFactura.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains
        Me.FechaFactura.Visible = True
        Me.FechaFactura.VisibleIndex = 1
        Me.FechaFactura.Width = 73
        '
        'NumeroFactura
        '
        Me.NumeroFactura.Caption = "Numero"
        Me.NumeroFactura.FieldName = "NumeroFactura"
        Me.NumeroFactura.Name = "NumeroFactura"
        Me.NumeroFactura.Visible = True
        Me.NumeroFactura.VisibleIndex = 2
        Me.NumeroFactura.Width = 64
        '
        'FechaRegistroF
        '
        Me.FechaRegistroF.Caption = "Fecha Registro"
        Me.FechaRegistroF.FieldName = "FechaRegistroF"
        Me.FechaRegistroF.Name = "FechaRegistroF"
        Me.FechaRegistroF.Visible = True
        Me.FechaRegistroF.VisibleIndex = 3
        Me.FechaRegistroF.Width = 78
        '
        'NombreCliente
        '
        Me.NombreCliente.Caption = "Nombre Cliente"
        Me.NombreCliente.FieldName = "NombreCliente"
        Me.NombreCliente.Name = "NombreCliente"
        Me.NombreCliente.Visible = True
        Me.NombreCliente.VisibleIndex = 4
        Me.NombreCliente.Width = 158
        '
        'MONEDA
        '
        Me.MONEDA.Caption = "MONEDA"
        Me.MONEDA.FieldName = "MONEDA"
        Me.MONEDA.Name = "MONEDA"
        Me.MONEDA.Visible = True
        Me.MONEDA.VisibleIndex = 5
        Me.MONEDA.Width = 64
        '
        'Total
        '
        Me.Total.Caption = "Total"
        Me.Total.DisplayFormat.FormatString = "N2"
        Me.Total.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.Total.FieldName = "Total"
        Me.Total.Name = "Total"
        Me.Total.Visible = True
        Me.Total.VisibleIndex = 6
        Me.Total.Width = 81
        '
        'estado
        '
        Me.estado.Caption = "Estado"
        Me.estado.FieldName = "estado"
        Me.estado.Name = "estado"
        Me.estado.Visible = True
        Me.estado.VisibleIndex = 7
        Me.estado.Width = 58
        '
        'TipoFactura
        '
        Me.TipoFactura.Caption = "Tipo Factura"
        Me.TipoFactura.FieldName = "TipoFactura"
        Me.TipoFactura.Name = "TipoFactura"
        Me.TipoFactura.Visible = True
        Me.TipoFactura.VisibleIndex = 8
        Me.TipoFactura.Width = 66
        '
        'NombreUsuario
        '
        Me.NombreUsuario.Caption = "Usuario"
        Me.NombreUsuario.FieldName = "NombreUsuario"
        Me.NombreUsuario.Name = "NombreUsuario"
        Me.NombreUsuario.Visible = True
        Me.NombreUsuario.VisibleIndex = 9
        Me.NombreUsuario.Width = 150
        '
        'registro
        '
        Me.registro.Caption = "registro"
        Me.registro.FieldName = "registro"
        Me.registro.Name = "registro"
        Me.registro.Width = 20
        '
        'agenregistro
        '
        Me.agenregistro.Caption = "agenregistro"
        Me.agenregistro.FieldName = "agenregistro"
        Me.agenregistro.Name = "agenregistro"
        Me.agenregistro.Width = 20
        '
        'SubTotal
        '
        Me.SubTotal.Caption = "SubTotal"
        Me.SubTotal.FieldName = "SubTotal"
        Me.SubTotal.Name = "SubTotal"
        Me.SubTotal.Width = 112
        '
        'IdMoneda
        '
        Me.IdMoneda.Caption = "IdMoneda"
        Me.IdMoneda.FieldName = "IdMoneda"
        Me.IdMoneda.Name = "IdMoneda"
        Me.IdMoneda.Width = 50
        '
        'ugbFiltros
        '
        Me.ugbFiltros.BorderStyle = Infragistics.Win.Misc.GroupBoxBorderStyle.Rectangular3D
        Me.ugbFiltros.CaptionAlignment = Infragistics.Win.Misc.GroupBoxCaptionAlignment.Center
        Me.ugbFiltros.Controls.Add(Me.cmbCliente)
        Me.ugbFiltros.Controls.Add(Me.Label1)
        Me.ugbFiltros.Controls.Add(Me.cmbTipoFactura)
        Me.ugbFiltros.Controls.Add(Me.deFechaFin)
        Me.ugbFiltros.Controls.Add(Me.deFechaInicio)
        Me.ugbFiltros.Controls.Add(Me.lbFechaFin)
        Me.ugbFiltros.Controls.Add(Me.lbTipoFactura)
        Me.ugbFiltros.Controls.Add(Me.lbFechaInicio)
        Me.ugbFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.ugbFiltros.Location = New System.Drawing.Point(0, 0)
        Me.ugbFiltros.Name = "ugbFiltros"
        Me.ugbFiltros.Size = New System.Drawing.Size(1107, 87)
        Me.ugbFiltros.TabIndex = 3
        Me.ugbFiltros.Text = "FILTROS"
        Me.ugbFiltros.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2007
        '
        'cmbCliente
        '
        Me.cmbCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCliente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbCliente.FormattingEnabled = True
        Me.cmbCliente.ItemHeight = 14
        Me.cmbCliente.Location = New System.Drawing.Point(131, 55)
        Me.cmbCliente.Name = "cmbCliente"
        Me.cmbCliente.Size = New System.Drawing.Size(236, 20)
        Me.cmbCliente.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbCliente.TabIndex = 54
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label1.Location = New System.Drawing.Point(57, 55)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "Cliente:"
        '
        'cmbTipoFactura
        '
        Me.cmbTipoFactura.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbTipoFactura.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbTipoFactura.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbTipoFactura.FormattingEnabled = True
        Me.cmbTipoFactura.ItemHeight = 14
        Me.cmbTipoFactura.Location = New System.Drawing.Point(462, 55)
        Me.cmbTipoFactura.Name = "cmbTipoFactura"
        Me.cmbTipoFactura.Size = New System.Drawing.Size(153, 20)
        Me.cmbTipoFactura.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbTipoFactura.TabIndex = 52
        '
        'deFechaFin
        '
        Me.deFechaFin.EditValue = Nothing
        Me.deFechaFin.Location = New System.Drawing.Point(462, 29)
        Me.deFechaFin.Name = "deFechaFin"
        Me.deFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Size = New System.Drawing.Size(153, 20)
        Me.deFechaFin.TabIndex = 51
        '
        'deFechaInicio
        '
        Me.deFechaInicio.EditValue = Nothing
        Me.deFechaInicio.Location = New System.Drawing.Point(131, 29)
        Me.deFechaInicio.Name = "deFechaInicio"
        Me.deFechaInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Size = New System.Drawing.Size(236, 20)
        Me.deFechaInicio.TabIndex = 50
        '
        'lbFechaFin
        '
        Me.lbFechaFin.AutoSize = True
        Me.lbFechaFin.BackColor = System.Drawing.Color.Transparent
        Me.lbFechaFin.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbFechaFin.Location = New System.Drawing.Point(403, 31)
        Me.lbFechaFin.Name = "lbFechaFin"
        Me.lbFechaFin.Size = New System.Drawing.Size(57, 13)
        Me.lbFechaFin.TabIndex = 49
        Me.lbFechaFin.Text = "Fecha Fin:"
        '
        'lbTipoFactura
        '
        Me.lbTipoFactura.AutoSize = True
        Me.lbTipoFactura.BackColor = System.Drawing.Color.Transparent
        Me.lbTipoFactura.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbTipoFactura.Location = New System.Drawing.Point(388, 55)
        Me.lbTipoFactura.Name = "lbTipoFactura"
        Me.lbTipoFactura.Size = New System.Drawing.Size(70, 13)
        Me.lbTipoFactura.TabIndex = 0
        Me.lbTipoFactura.Text = "Tipo Factura:"
        '
        'lbFechaInicio
        '
        Me.lbFechaInicio.AutoSize = True
        Me.lbFechaInicio.BackColor = System.Drawing.Color.Transparent
        Me.lbFechaInicio.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbFechaInicio.Location = New System.Drawing.Point(59, 31)
        Me.lbFechaInicio.Name = "lbFechaInicio"
        Me.lbFechaInicio.Size = New System.Drawing.Size(68, 13)
        Me.lbFechaInicio.TabIndex = 0
        Me.lbFechaInicio.Text = "Fecho Inicio:"
        '
        'UltraGroupBox1
        '
        Me.UltraGroupBox1.BorderStyle = Infragistics.Win.Misc.GroupBoxBorderStyle.Rectangular3D
        Me.UltraGroupBox1.CaptionAlignment = Infragistics.Win.Misc.GroupBoxCaptionAlignment.Center
        Me.UltraGroupBox1.Controls.Add(Me.gcvFacturas)
        Me.UltraGroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.UltraGroupBox1.Location = New System.Drawing.Point(0, 87)
        Me.UltraGroupBox1.Name = "UltraGroupBox1"
        Me.UltraGroupBox1.Size = New System.Drawing.Size(1107, 454)
        Me.UltraGroupBox1.TabIndex = 4
        Me.UltraGroupBox1.Text = "DETALLE FACTURAS"
        Me.UltraGroupBox1.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2007
        '
        'frmConsultaFacturas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1107, 544)
        Me.Controls.Add(Me.UltraGroupBox1)
        Me.Controls.Add(Me.ugbFiltros)
        Me.DoubleBuffered = True
        Me.Name = "frmConsultaFacturas"
        Me.Text = "frmConsultaFacturas"
        CType(Me.gcvFacturas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvFacturas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAnular, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnImpresion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ugbFiltros, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ugbFiltros.ResumeLayout(False)
        Me.ugbFiltros.PerformLayout()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraGroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents gcvFacturas As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvFacturas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ugbFiltros As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents deFechaFin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFechaInicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents lbFechaFin As Label
    Friend WithEvents lbTipoFactura As Label
    Friend WithEvents lbFechaInicio As Label
    Friend WithEvents cmbTipoFactura As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents UltraGroupBox1 As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents cmbCliente As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Label1 As Label
    Friend WithEvents FechaFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents NumeroFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents FechaRegistroF As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents NombreCliente As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Total As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents estado As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TipoFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents NombreUsuario As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents MONEDA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents cmdAnular As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnAnular As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents registro As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents cmdImpresion As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnImpresion As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents agenregistro As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SubTotal As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents IdMoneda As DevExpress.XtraGrid.Columns.GridColumn
End Class
