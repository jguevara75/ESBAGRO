Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports GVSoft.SistemaGerencial.Entidades
Imports System.Collections.Generic

Public Class PruebaGridView

    Private Sub PruebaGridView_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim objStream As IO.MemoryStream
        Dim dtDatos As DataTable = Nothing
        Dim lstDetalleCuadreCaja As List(Of SECuadreCajaDetalle) = Nothing

        objStream = New IO.MemoryStream(My.Resources.Template_Office2007)
        Infragistics.Win.AppStyling.StyleManager.Load(objStream)
        Infragistics.Win.AppStyling.StyleManager.Load("Windows7.isl", True, "windows7")
        UltraGrid1.StyleLibraryName = "windows7"
        UltraGrid1.UseAppStyling = True
        ' Infragistics.Win.Office2007ColorTable.ColorScheme = Office2007ColorScheme.Blue
        Infragistics.Win.WindowsVistaColorTable.ColorScheme = WindowsVistaColorScheme.Blue
        ' Infragistics.Win.Office2007ColorTable.CustomBlendColor = Color.Blue
        ' Infragistics.Win.WindowsVistaColorTable.ColorScheme = Color.Blue
        'dtDatos = RNSeguridad.ObtieneModulosxUsuarioTodos(0)
        'dtDatos = RNArqueoCaja.ObtieneFacturasYRecibosARealizarCierre(5, "A0019691C", "A0037727C", "A0000875", "A0000873", "2010-01-01", "2010-01-01")
        lstDetalleCuadreCaja = RNArqueoCaja.ObtieneFacturasYRecibosARealizarCierre(5, "B0000074", "B0000888", "A0000936", "B0006318", "2010-01-01 00:00:00.000", "2011-12-31 00:00:00.000")
        'UltraGrid1.DisplayLayout.ViewType = Infragistics.Win.UltraWinGrid..ViewType.OutlookGroupBy
        'UltraGrid1.DisplayLayout.Bands(0).ColHeadersVisible = False
        'UltraGrid1.DisplayLayout.Bands(0).Groups.Add("TipoDocumento")
        'UltraGrid1.DisplayLayout.Bands(0).Columns("IdTipoDocumento").Group = UltraGrid1.DisplayLayout.Bands(0).Groups("TipoDocumento")

        'UltraGrid1.DisplayLayout.Bands(0).Columns("IdModulo").Group = UltraGrid1.DisplayLayout.Bands(0).Groups("DesModulo")
        'With UltraGrid1.DisplayLayout.Bands(0)
        '    .Override.AllowColMoving = AllowColMoving.NotAllowed
        '    .Override.AllowColSwapping = AllowColSwapping.NotAllowed
        '    .Override.AllowColSizing = AllowColSizing.None
        '    .Override.AllowGroupBy = DefaultableBoolean.True
        '    .Override.AllowRowSummaries = AllowRowSummaries.True
        '    ' .Override.AllowUpdate = DefaultableBoolean.False
        'End With

        'ConfiguraGroup()
        'UltraGrid1.DataSource = dtDatos
        UltraGrid1.DataSource = lstDetalleCuadreCaja
        UltraGrid1.DataBind()
        'UltraGrid1.DisplayLayout.Bands(0).Columns(0).AllowGroupBy = DefaultableBoolean.True
        UltraGrid1.DisplayLayout.ViewStyleBand = UltraWinGrid.ViewStyleBand.OutlookGroupBy
        'UltraGrid1.DisplayLayout.Bands(0).Columns(0).GroupByMode = GroupByMode.Value
        UltraGrid1.DisplayLayout.GroupByBox.Prompt = "Prueba de grupos"
        'UltraGrid1.DisplayLayout.GroupByBox().
        'DataGridViewX1.Select()
        'DataGridViewX1.DataSource = dtDatos
        ' DataGridViewX1.DataBind()

    End Sub
    Function MontoTotalGrupo(ByVal i_oRow As UltraGridGroupByRow) As Double
        Dim iRowCount As Integer = 0
        Dim MontoTotal As Double = 0
        If i_oRow.Rows.Count > 0 Then
            For Each oRow As UltraGridRow In i_oRow.Rows
                MontoTotal += ConvierteADouble(oRow.Cells("MontoTotalDocumento").Value)
                'iRowCount += GroupRowCount(oRow)
            Next
        Else
            iRowCount = i_oRow.Rows.Count
        End If

        Return MontoTotal

    End Function
    Private Sub ConfiguraGroup()
        Dim band As UltraGridBand
        Dim group1 As UltraGridGroup = Nothing

        band = UltraGrid1.DisplayLayout.Bands(0)
        'UltraGrid1.DisplayLayout.ViewType = ViewType.OutlookGroupBy
        'band.Columns(4). =  ""
        'UltraGrid1.Rows.Band.Columns[0].IsGroupByColumn =  true 
        'UltraGrid1.
        'UltraGrid1.Rows.Band.Expandable = Expandable.Yes
        'band = UltraGrid1.DisplayLayout.Bands(0)

        'band.Groups.Clear()
        'group1 = band.Groups.Add("TipoDocumento", "TipoDocumento")

        'band.GroupHeadersVisible = False
        'band.Override.AllowGroupMoving = AllowGroupMoving.NotAllowed
        'band.Override.AllowColMoving = AllowColMoving.NotAllowed
        ''band.Override.AllowRowFiltering = DefaultableBoolean.True
        ''band.Columns("NumeroDocumento").Group = group1
        ''band.Columns("NumeroDocumento").AllowRowFiltering = DefaultableBoolean.True

        'band.Override.RowSpacingAfter = 5
        'band.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Raised

    End Sub

    Private Sub UltraGrid1_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles UltraGrid1.InitializeLayout
        Dim layout As UltraGridLayout = e.Layout
        Dim band As UltraGridBand = layout.Bands(0)
        Dim ColumnaMontoTotal As UltraGridColumn = band.Columns("MontoTotalDocumento")

        band.Columns("IdCuadre").Hidden = True
        band.Columns("IdMoneda").Hidden = True
        band.Columns("FechaIngreso").Hidden = True
        band.Columns("FechaIngresoNum").Hidden = True
        band.Columns("FechaDocumentoNum").Hidden = True
        ColumnaMontoTotal.Format = "###,###,###.00"
        'ColumnaMontoTotal.DataType = TypeOf(double)
        layout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
        band.Summaries.Add(SummaryType.Sum, ColumnaMontoTotal, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn)
        band.Override.SummaryDisplayArea = SummaryDisplayAreas.Bottom

        e.Layout.Bands(0).SortedColumns.Add("DescripcionTipoDocumento", False, True)
        e.Layout.GroupByBox.Hidden = True


    End Sub

    Private Sub UltraGrid1_InitializeGroupByRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeGroupByRowEventArgs) Handles UltraGrid1.InitializeGroupByRow
        Dim grRow As Infragistics.Win.UltraWinGrid.UltraGridGroupByRow = e.Row

        grRow.Description &= " Monto Total: " & Format(MontoTotalGrupo(grRow), "###,###,###.00")
        'grRow.Text &= " Total " & e.Row.Column("MontoTotal") & ")"
        'grRow.Description &= " Total "
    End Sub
End Class