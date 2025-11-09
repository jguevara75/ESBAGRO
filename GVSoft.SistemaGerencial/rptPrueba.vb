Imports DataDynamics.ActiveReports 
Imports DataDynamics.ActiveReports.Document 

Public Class rptPrueba
    Dim html As New DataDynamics.ActiveReports.Export.Html.HtmlExport
    Dim pdf As New DataDynamics.ActiveReports.Export.Pdf.PdfExport
    Dim rtf As New DataDynamics.ActiveReports.Export.Rtf.RtfExport
    Dim tiff As New DataDynamics.ActiveReports.Export.Tiff.TiffExport
    Dim excel As New DataDynamics.ActiveReports.Export.Xls.XlsExport

        

    Private Sub rptPrueba_ReportStart(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart
        Select Case intRptExportar
            Case 1 : excel.Export(Me.Document, strNombreArchivo)
            Case 2 : html.Export(Me.Document, strNombreArchivo)
            Case 3 : pdf.Export(Me.Document, strNombreArchivo)
            Case 4 : rtf.Export(Me.Document, strNombreArchivo)
            Case 5 : tiff.Export(Me.Document, strNombreArchivo)
        End Select

        Me.PageSettings.PaperHeight = 11.0F
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PageSettings.PaperWidth = 7.5F

    End Sub
End Class
