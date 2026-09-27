Public Class FormStampa
    ' Questa variabile ci dirà quale report usare
    Public ModalitaStampa As String = "SINGOLO" ' Può essere: "SINGOLO", "GRUPPI", "SINGOLO_TUBO", "GRUPPI_TUBO"
    Public DatiDaStampare As DataTable

    Private Sub FormStampa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        rvScatole.LocalReport.DataSources.Clear()

        Dim nomeDataSetInReport As String = ""

        ' Impostiamo il file .rdlc e il nome del DataSet corretto in base alla ModalitaStampa
        Select Case ModalitaStampa
            Case "SINGOLO"
                rvScatole.LocalReport.ReportEmbeddedResource = "TuboScatola.ReportScatole.rdlc"
                nomeDataSetInReport = "dsScatoleStampa"

            Case "GRUPPI"
                rvScatole.LocalReport.ReportEmbeddedResource = "TuboScatola.ReportScatole_Gruppi.rdlc"
                nomeDataSetInReport = "dsScatoleStampa"

            Case "SINGOLO_TUBO"
                rvScatole.LocalReport.ReportEmbeddedResource = "TuboScatola.ReportTubo.rdlc"
                nomeDataSetInReport = "DataSetTubo"

            Case "GRUPPI_TUBO"
                rvScatole.LocalReport.ReportEmbeddedResource = "TuboScatola.ReportTubo_Gruppi.rdlc"
                nomeDataSetInReport = "DataSetTubo"
        End Select

        ' Colleghiamo la fonte dati
        If DatiDaStampare IsNot Nothing AndAlso nomeDataSetInReport <> "" Then
            Dim rds As New Microsoft.Reporting.WinForms.ReportDataSource(nomeDataSetInReport, DatiDaStampare)
            rvScatole.LocalReport.DataSources.Add(rds)
        End If

        rvScatole.RefreshReport()
    End Sub
End Class