Public Class FormFilo

    ' Blocco 1: Dichiarazioni, conversione decimale e routine base
    '--------------------------------------------------------------

    ' Variabile per capire se è stata selezionata una riga/cella
    Public CellaSelezionata As Boolean = False
    ' Variabile per capire se stiamo creando un nuovo filo (0) o modificandone uno esistente
    Private IDCorrente As Integer = 0

    ' Stringa di connessione dinamica al database
    Private stringaConnessione As String = ""

    ' Funzione salvagente per trasformare il testo in numero decimale
    Private Function ConvertiInDecimale(testo As String) As Decimal
        Dim valoreDecimale As Decimal = 0
        If String.IsNullOrWhiteSpace(testo) Then Return 0
        Decimal.TryParse(testo.Replace(".", ","), valoreDecimale)
        Return valoreDecimale
    End Function

    Public Sub DeselezionaLibFiloDataGridView()
        LibFiloDataGridView.CurrentCell = Nothing
        LibFiloDataGridView.ClearSelection()
    End Sub

    Public Sub SvuotaCampiFilo()
        TipofiloTextBox.Clear()
        SezioneFiloTextBox.Clear()
        DiametroEsternoFiloTextBox.Clear()
        LunghezzaFiloTextBox.Text = "100"
        ColoreFiloTextBox.Clear()
        SupEstFiloLabel.Text = "0,00"
        NoteColoreFiloTextBox.Clear()
        NoteFiloTextBox.Clear()
    End Sub

    Public Sub AbilitaCampiFilo()
        TipofiloTextBox.ReadOnly = False
        SezioneFiloTextBox.ReadOnly = False
        DiametroEsternoFiloTextBox.ReadOnly = False
        LunghezzaFiloTextBox.ReadOnly = False
        ColoreFiloTextBox.ReadOnly = False
        NoteColoreFiloTextBox.ReadOnly = False
        NoteFiloTextBox.ReadOnly = False
    End Sub

    Public Sub DisabilitaCampiFilo()
        TipofiloTextBox.ReadOnly = True
        SezioneFiloTextBox.ReadOnly = True
        DiametroEsternoFiloTextBox.ReadOnly = True
        LunghezzaFiloTextBox.ReadOnly = True
        ColoreFiloTextBox.ReadOnly = True
        NoteColoreFiloTextBox.ReadOnly = True
        NoteFiloTextBox.ReadOnly = True
    End Sub
    ' Blocco 2:Calcolo automatico, Inizializzazione in FormFilo_Load, Caricamento della griglia 
    '-------------------------------------------------------------------------------------------
    ' --- CALCOLO SUPERFICIE ESTERNA FILO (mm²) ---
    Private Sub CalcolaSuperficieFilo()
        Dim diamEst As Decimal = ConvertiInDecimale(DiametroEsternoFiloTextBox.Text)

        If diamEst > 0D Then
            Dim raggio As Double = CDbl(diamEst) / 2.0
            Dim areaEst As Double = Math.PI * Math.Pow(raggio, 2)
            SupEstFiloLabel.Text = Math.Round(areaEst, 2).ToString("N2")
        Else
            SupEstFiloLabel.Text = "0,00"
        End If
    End Sub

    Private Sub DiametroEsternoFiloTextBox_TextChanged(sender As Object, e As EventArgs) Handles DiametroEsternoFiloTextBox.TextChanged
        CalcolaSuperficieFilo()
    End Sub

    Private Sub DecimaliFilo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles SezioneFiloTextBox.KeyPress, DiametroEsternoFiloTextBox.KeyPress, LunghezzaFiloTextBox.KeyPress
        Dim txt As TextBox = CType(sender, TextBox)

        If e.KeyChar = "."c Then
            e.KeyChar = ","c
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> ","c Then
            e.Handled = True
        End If

        If e.KeyChar = ","c AndAlso txt.Text.Contains(",") Then
            e.Handled = True
        End If
    End Sub

    ' --- INIZIALIZZAZIONE FORM ---
    Private Sub FormFilo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KeyPreview = True
        Try
            Dim cartellaEseguibile As String = Application.StartupPath
            Dim percorsoDatabase As String = ""

            If cartellaEseguibile.Contains("bin") Then
                Dim percorsoProgettoPrincipale As String = "I:\VisualStudio 2022\Progetto TuboScatola\TuboScatola\TuboScatola"
                percorsoDatabase = System.IO.Path.Combine(percorsoProgettoPrincipale, "DatabaseImpianti.mdf")
            Else
                percorsoDatabase = System.IO.Path.Combine(cartellaEseguibile, "DatabaseImpianti.mdf")
            End If

            Dim cartellaDelFile As String = System.IO.Path.GetDirectoryName(percorsoDatabase)
            AppDomain.CurrentDomain.SetData("DataDirectory", cartellaDelFile)

            stringaConnessione = $"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={percorsoDatabase};Integrated Security=True;Encrypt=False"

            DisabilitaCampiFilo()
            CaricaDatiGriglia()
            NotificaFiloToolStripStatusLabel.Text = "Pronto. Connessione database fili eseguita."
            DeselezionaLibFiloDataGridView()

        Catch ex As Exception
            MessageBox.Show("Errore durante l'inizializzazione del database: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- CARICAMENTO DATAGRIDVIEW ---
    Private Sub CaricaDatiGriglia()
        Try
            Using connessione As New Microsoft.Data.SqlClient.SqlConnection(stringaConnessione)
                Dim querySql As String = "SELECT * FROM LibFilo ORDER BY TipoFilo, Sezione, Colore"
                Dim adattatore As New Microsoft.Data.SqlClient.SqlDataAdapter(querySql, connessione)
                Dim tabellaDati As New DataTable()
                adattatore.Fill(tabellaDati)

                LibFiloDataGridView.DataSource = tabellaDati
                LibFiloDataGridView.AutoGenerateColumns = True

                If LibFiloDataGridView.Columns.Contains("Id") Then
                    LibFiloDataGridView.Columns("Id").Visible = False
                End If
            End Using
        Catch ex As Exception
            NotificaFiloToolStripStatusLabel.Text = "Errore caricamento griglia: " & ex.Message
        End Try
    End Sub

    ' --- SELEZIONE RECORD DALLA GRIGLIA ---
    Private Sub LibFiloDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles LibFiloDataGridView.CellClick
        If e.RowIndex >= 0 Then
            Dim rigaSelezionata As DataGridViewRow = LibFiloDataGridView.Rows(e.RowIndex)

            If rigaSelezionata.IsNewRow Then
                DeselezionaLibFiloDataGridView()
                DisabilitaCampiFilo()
                SvuotaCampiFilo()
                IDCorrente = 0
                CellaSelezionata = False
                NotificaFiloToolStripStatusLabel.Text = "Selezione errata..."
                Exit Sub
            End If

            CellaSelezionata = True
            NavigazioneFiloToolStripLabel.Text = (e.RowIndex + 1).ToString()

            If Not IsDBNull(rigaSelezionata.Cells("Id").Value) AndAlso rigaSelezionata.Cells("Id").Value IsNot Nothing Then
                IDCorrente = Convert.ToInt32(rigaSelezionata.Cells("Id").Value)
            Else
                IDCorrente = 0
            End If

            TipofiloTextBox.Text = If(rigaSelezionata.Cells("TipoFilo").Value?.ToString(), "")
            SezioneFiloTextBox.Text = If(rigaSelezionata.Cells("Sezione").Value?.ToString(), "")
            DiametroEsternoFiloTextBox.Text = If(rigaSelezionata.Cells("DiametroEsterno").Value?.ToString(), "")
            LunghezzaFiloTextBox.Text = If(rigaSelezionata.Cells("LunghezzaFilo").Value?.ToString(), "100")
            ColoreFiloTextBox.Text = If(rigaSelezionata.Cells("Colore").Value?.ToString(), "")
            NoteColoreFiloTextBox.Text = If(rigaSelezionata.Cells("NoteColore").Value?.ToString(), "")
            NoteFiloTextBox.Text = If(rigaSelezionata.Cells("Note").Value?.ToString(), "")

            CalcolaSuperficieFilo()

            NotificaFiloToolStripStatusLabel.Text = "Filo selezionato: " & TipofiloTextBox.Text & " " & SezioneFiloTextBox.Text & " mm²"
            NotificaFiliLabel.Text = "Record filo selezionato..."
        End If
    End Sub
    ' Blocco 3: Nuovo, Modifica, Salva
    '----------------------------------
    ' --- NUOVO INSERIMENTO ---
    Private Sub NuovoFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles NuovoFiloToolStripButton.Click
        IDCorrente = 0
        AbilitaCampiFilo()
        SvuotaCampiFilo()

        NotificaFiloToolStripStatusLabel.Text = "Inserimento nuovo filo... Compila i campi e premi Salva."
        NotificaFiliLabel.Text = "Nuovo filo..."
        TipofiloTextBox.Focus()
    End Sub

    ' --- MODIFICA RECORD ---
    Private Sub ModificaFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles ModificaFiloToolStripButton.Click
        If CellaSelezionata AndAlso IDCorrente <> 0 Then
            AbilitaCampiFilo()
            NotificaFiloToolStripStatusLabel.Text = "Modalità modifica dati filo attiva."
            NotificaFiliLabel.Text = "Modifica record filo..."
            TipofiloTextBox.Focus()
        Else
            DisabilitaCampiFilo()
            MessageBox.Show("Selezionare prima un record dalla griglia...", "Selezione mancante", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' --- SALVATAGGIO / AGGIORNAMENTO ---
    Private Sub SalvaFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles SalvaFiloToolStripButton.Click
        If String.IsNullOrWhiteSpace(SezioneFiloTextBox.Text) OrElse String.IsNullOrWhiteSpace(DiametroEsternoFiloTextBox.Text) Then
            MessageBox.Show("Inserire almeno la Sezione e il Diametro Esterno per salvare.", "Dati mancanti", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        CalcolaSuperficieFilo()

        Try
            Using connessione As New Microsoft.Data.SqlClient.SqlConnection(stringaConnessione)
                connessione.Open()
                Dim querySql As String

                If IDCorrente = 0 Then
                    querySql = "INSERT INTO LibFilo (TipoFilo, Sezione, DiametroEsterno, LunghezzaFilo, Colore, SupEstFilo, NoteColore, Note) " &
                               "VALUES (@tipoFilo, @sezione, @diamEst, @lunghezza, @colore, @supEst, @noteColore, @note)"
                Else
                    querySql = "UPDATE LibFilo SET TipoFilo=@tipoFilo, Sezione=@sezione, DiametroEsterno=@diamEst, " &
                               "LunghezzaFilo=@lunghezza, Colore=@colore, SupEstFilo=@supEst, NoteColore=@noteColore, Note=@note " &
                               "WHERE Id=@id"
                End If

                Using comando As New Microsoft.Data.SqlClient.SqlCommand(querySql, connessione)
                    Dim valLunghezza As Decimal = ConvertiInDecimale(LunghezzaFiloTextBox.Text)
                    If valLunghezza <= 0D Then valLunghezza = 100D

                    comando.Parameters.AddWithValue("@tipoFilo", TipofiloTextBox.Text.Trim())
                    comando.Parameters.AddWithValue("@sezione", CDbl(ConvertiInDecimale(SezioneFiloTextBox.Text)))
                    comando.Parameters.AddWithValue("@diamEst", CDbl(ConvertiInDecimale(DiametroEsternoFiloTextBox.Text)))
                    comando.Parameters.AddWithValue("@lunghezza", CDbl(valLunghezza))
                    comando.Parameters.AddWithValue("@colore", ColoreFiloTextBox.Text.Trim())
                    comando.Parameters.AddWithValue("@supEst", CDbl(ConvertiInDecimale(SupEstFiloLabel.Text)))
                    comando.Parameters.AddWithValue("@noteColore", NoteColoreFiloTextBox.Text.Trim())
                    comando.Parameters.AddWithValue("@note", NoteFiloTextBox.Text.Trim())

                    If IDCorrente <> 0 Then
                        comando.Parameters.AddWithValue("@id", IDCorrente)
                    End If

                    comando.ExecuteNonQuery()
                End Using
            End Using

            DisabilitaCampiFilo()
            NotificaFiloToolStripStatusLabel.Text = "Filo '" & TipofiloTextBox.Text.Trim() & " " & SezioneFiloTextBox.Text.Trim() & " mm²' salvato alle " & DateTime.Now.ToString("HH:mm:ss")
            NotificaFiliLabel.Text = "Salvato record filo..."

            CaricaDatiGriglia()
            DeselezionaLibFiloDataGridView()
            CellaSelezionata = False

        Catch ex As Exception
            MessageBox.Show("Errore durante il salvataggio nel database: " & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- ELIMINAZIONE RECORD ---
    Private Sub EliminaFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles EliminaFiloToolStripButton.Click
        If IDCorrente = 0 Then
            MessageBox.Show("Seleziona un filo dalla griglia prima di eliminarlo.", "Nessuna selezione", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim conferma As DialogResult = MessageBox.Show("Sei sicuro di voler eliminare definitivamente il filo selezionato?", "Conferma eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If conferma = DialogResult.Yes Then
            Try
                Using connessione As New Microsoft.Data.SqlClient.SqlConnection(stringaConnessione)
                    connessione.Open()
                    Dim querySql As String = "DELETE FROM LibFilo WHERE Id = @id"

                    Using comando As New Microsoft.Data.SqlClient.SqlCommand(querySql, connessione)
                        comando.Parameters.AddWithValue("@id", IDCorrente)
                        comando.ExecuteNonQuery()
                    End Using
                End Using

                NotificaFiloToolStripStatusLabel.Text = "Filo eliminato con successo."
                NotificaFiliLabel.Text = "Record filo eliminato..."
                IDCorrente = 0
                CellaSelezionata = False
                SvuotaCampiFilo()
                DisabilitaCampiFilo()
                CaricaDatiGriglia()
                DeselezionaLibFiloDataGridView()

            Catch ex As Exception
                MessageBox.Show("Errore durante l'eliminazione: " & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    'Passiamo al Blocco 4: navigazione tra i record
    '-----------------------------------------------
    ' --- NAVIGAZIONE RECORD ---
    Private Sub SelezionaRigaFilo(indice As Integer)
        Dim totaleRighe As Integer = LibFiloDataGridView.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow)

        If totaleRighe = 0 Then Exit Sub

        If indice < 0 Then indice = 0
        If indice >= totaleRighe Then indice = totaleRighe - 1

        Dim primaCellaVisibile As DataGridViewCell = Nothing
        For Each cella As DataGridViewCell In LibFiloDataGridView.Rows(indice).Cells
            If cella.Visible Then
                primaCellaVisibile = cella
                Exit For
            End If
        Next

        If primaCellaVisibile IsNot Nothing Then
            LibFiloDataGridView.ClearSelection()
            LibFiloDataGridView.Rows(indice).Selected = True
            LibFiloDataGridView.CurrentCell = primaCellaVisibile
        End If

        Dim colIndex As Integer = If(primaCellaVisibile IsNot Nothing, primaCellaVisibile.ColumnIndex, 0)
        LibFiloDataGridView_CellClick(LibFiloDataGridView, New DataGridViewCellEventArgs(colIndex, indice))
    End Sub

    Private Sub InizioFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles InizioFiloToolStripButton.Click
        SelezionaRigaFilo(0)
        NotificaFiloToolStripStatusLabel.Text = "Posizionato sul primo record filo."
    End Sub

    Private Sub AvantiFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles AvantiFiloToolStripButton.Click
        Dim indiceCorrente As Integer = If(LibFiloDataGridView.CurrentRow IsNot Nothing AndAlso CellaSelezionata, LibFiloDataGridView.CurrentRow.Index, -1)
        SelezionaRigaFilo(indiceCorrente + 1)
        NotificaFiloToolStripStatusLabel.Text = "Record filo successivo."
    End Sub

    Private Sub IndietroFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles IndietroFiloToolStripButton.Click
        Dim indiceCorrente As Integer = If(LibFiloDataGridView.CurrentRow IsNot Nothing AndAlso CellaSelezionata, LibFiloDataGridView.CurrentRow.Index, 0)
        SelezionaRigaFilo(indiceCorrente - 1)
        NotificaFiloToolStripStatusLabel.Text = "Record filo precedente."
    End Sub

    Private Sub FineFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles FineFiloToolStripButton.Click
        Dim totaleRighe As Integer = LibFiloDataGridView.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow)
        SelezionaRigaFilo(totaleRighe - 1)
        NotificaFiloToolStripStatusLabel.Text = "Posizionato sull'ultimo record filo."
    End Sub

    ' --- FILTRO E RICERCA ---
    Public Sub FiltraGriglia(colonna As String, valore As String)
        If LibFiloDataGridView.DataSource IsNot Nothing Then
            Dim dt As DataTable = CType(LibFiloDataGridView.DataSource, DataTable)

            If Not String.IsNullOrEmpty(colonna) AndAlso Not String.IsNullOrEmpty(valore) Then
                dt.DefaultView.RowFilter = String.Format("{0} LIKE '%{1}%'", colonna, valore.Replace("'", "''"))
                NotificaFiloToolStripStatusLabel.Text = $"Filtro applicato su {colonna}: '{valore}'."
            Else
                dt.DefaultView.RowFilter = ""
                NotificaFiloToolStripStatusLabel.Text = "Filtro rimosso. Tutti i fili visualizzati."
            End If

            AnnullaRicercaFiloToolStripButton.Enabled = (dt.DefaultView.RowFilter <> "")
        End If
    End Sub

    Private Sub AnnullaRicercaFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles AnnullaRicercaFiloToolStripButton.Click
        FiltraGriglia("", "")
    End Sub

    ' --- CHIUSURA E TASTO ESC ---
    Private Sub EsciToolStripButton_Click(sender As Object, e As EventArgs) Handles EsciToolStripButton.Click
        NavigazioneFiloToolStripLabel.Text = "- Navigazione -"
        CellaSelezionata = False
        Me.Dispose()
    End Sub

    Private Sub FormFilo_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            If CellaSelezionata Then
                DeselezionaLibFiloDataGridView()
                DisabilitaCampiFilo()
                NotificaFiloToolStripStatusLabel.Text = "Modalità modifica/selezione disattivata."
            Else
                Me.Dispose()
            End If
            CellaSelezionata = False
        End If
    End Sub
    'Passiamo al Blocco 5: Esporta DB Filo, Importa DB Filo
    '-------------------------------------------------------
    ' --- IMPORTAZIONE, ESPORTAZIONE ED ELIMINAZIONE XML ---
    Private Sub ImportaDBFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles ImportaDBFiloToolStripButton.Click
        Dim openFileDialog As New OpenFileDialog With {
            .Filter = "File XML (*.xml)|*.xml",
            .Title = "Seleziona il file XML dei Fili da importare"
        }

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Try
                Dim tabellaXml As New DataTable()
                tabellaXml.ReadXml(openFileDialog.FileName)

                If tabellaXml.Rows.Count = 0 Then
                    MessageBox.Show("Il file XML selezionato non contiene record.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Using connessione As New Microsoft.Data.SqlClient.SqlConnection(stringaConnessione)
                    connessione.Open()
                    Using transazione As Microsoft.Data.SqlClient.SqlTransaction = connessione.BeginTransaction()
                        Try
                            Dim queryDelete As String = "DELETE FROM LibFilo"
                            Using comandoDelete As New Microsoft.Data.SqlClient.SqlCommand(queryDelete, connessione, transazione)
                                comandoDelete.ExecuteNonQuery()
                            End Using

                            Dim queryInsert As String = "INSERT INTO LibFilo (TipoFilo, Sezione, DiametroEsterno, LunghezzaFilo, Colore, SupEstFilo, NoteColore, Note) " &
                                                      "VALUES (@tipoFilo, @sezione, @diamEst, @lunghezza, @colore, @supEst, @noteColore, @note)"

                            Using comandoInsert As New Microsoft.Data.SqlClient.SqlCommand(queryInsert, connessione, transazione)
                                For Each rigaXml As DataRow In tabellaXml.Rows
                                    Dim tFilo As String = If(rigaXml.Table.Columns.Contains("TipoFilo") AndAlso Not IsDBNull(rigaXml("TipoFilo")), rigaXml("TipoFilo").ToString(), "")
                                    Dim sez As Double = If(rigaXml.Table.Columns.Contains("Sezione") AndAlso Not IsDBNull(rigaXml("Sezione")), Convert.ToDouble(rigaXml("Sezione")), 0)
                                    Dim dEst As Double = If(rigaXml.Table.Columns.Contains("DiametroEsterno") AndAlso Not IsDBNull(rigaXml("DiametroEsterno")), Convert.ToDouble(rigaXml("DiametroEsterno")), 0)
                                    Dim lung As Double = If(rigaXml.Table.Columns.Contains("LunghezzaFilo") AndAlso Not IsDBNull(rigaXml("LunghezzaFilo")), Convert.ToDouble(rigaXml("LunghezzaFilo")), 100)
                                    Dim col As String = If(rigaXml.Table.Columns.Contains("Colore") AndAlso Not IsDBNull(rigaXml("Colore")), rigaXml("Colore").ToString(), "")
                                    Dim supCalcolata As Double = Math.Round(Math.PI * Math.Pow(dEst / 2.0, 2), 2)
                                    Dim supEst As Double = If(rigaXml.Table.Columns.Contains("SupEstFilo") AndAlso Not IsDBNull(rigaXml("SupEstFilo")) AndAlso Convert.ToDouble(rigaXml("SupEstFilo")) > 0, Convert.ToDouble(rigaXml("SupEstFilo")), supCalcolata)
                                    Dim nCol As String = If(rigaXml.Table.Columns.Contains("NoteColore") AndAlso Not IsDBNull(rigaXml("NoteColore")), rigaXml("NoteColore").ToString(), "")
                                    Dim nFilo As String = If(rigaXml.Table.Columns.Contains("Note") AndAlso Not IsDBNull(rigaXml("Note")), rigaXml("Note").ToString(), "")

                                    comandoInsert.Parameters.Clear()
                                    comandoInsert.Parameters.AddWithValue("@tipoFilo", tFilo)
                                    comandoInsert.Parameters.AddWithValue("@sezione", sez)
                                    comandoInsert.Parameters.AddWithValue("@diamEst", dEst)
                                    comandoInsert.Parameters.AddWithValue("@lunghezza", lung)
                                    comandoInsert.Parameters.AddWithValue("@colore", col)
                                    comandoInsert.Parameters.AddWithValue("@supEst", supEst)
                                    comandoInsert.Parameters.AddWithValue("@noteColore", nCol)
                                    comandoInsert.Parameters.AddWithValue("@note", nFilo)
                                    comandoInsert.ExecuteNonQuery()
                                Next
                            End Using

                            transazione.Commit()
                            NotificaFiloToolStripStatusLabel.Text = "Database Fili importato con successo alle " & DateTime.Now.ToString("HH:mm:ss")
                            NotificaFiliLabel.Text = "Importazione completata..."
                            MessageBox.Show("Importazione completata con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            CaricaDatiGriglia()
                            DeselezionaLibFiloDataGridView()
                            CellaSelezionata = False

                        Catch ex As Exception
                            transazione.Rollback()
                            Throw
                        End Try
                    End Using
                End Using

            Catch ex As Exception
                NotificaFiloToolStripStatusLabel.Text = "Errore durante l'importazione del database fili."
                MessageBox.Show($"Errore durante l'importazione: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub EsportaDBFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles EsportaDBFiloToolStripButton.Click
        Dim saveDialog As New SaveFileDialog With {
            .Filter = "File XML (*.xml)|*.xml",
            .Title = "Esporta database Fili",
            .FileName = "BackupFili.xml"
        }

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Try
                If LibFiloDataGridView.DataSource IsNot Nothing Then
                    Dim tabellaDati As DataTable = CType(LibFiloDataGridView.DataSource, DataTable)
                    tabellaDati.TableName = "LibFilo"
                    tabellaDati.WriteXml(saveDialog.FileName, XmlWriteMode.WriteSchema)
                    NotificaFiloToolStripStatusLabel.Text = "Database Fili esportato in '" & System.IO.Path.GetFileName(saveDialog.FileName) & "'."
                    NotificaFiliLabel.Text = "Esportazione completata..."
                    MessageBox.Show("Esportazione completata con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                NotificaFiloToolStripStatusLabel.Text = "Errore durante l'esportazione del database fili."
                MessageBox.Show($"Errore durante l'esportazione: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub EliminaDBFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles EliminaDBFiloToolStripButton.Click
        Dim pConf As DialogResult = MessageBox.Show("Stai per cancellare DEFINITIVAMENTE tutti i fili dal database. Continuare?", "PULIZIA TOTALE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If pConf = DialogResult.Yes Then
            Dim sConf As DialogResult = MessageBox.Show("Sei veramente sicuro? L'operazione non è annullabile.", "CONFERMA CRITICA", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            If sConf = DialogResult.Yes Then
                Try
                    Using connessione As New Microsoft.Data.SqlClient.SqlConnection(stringaConnessione)
                        connessione.Open()
                        Using comando As New Microsoft.Data.SqlClient.SqlCommand("DELETE FROM LibFilo", connessione)
                            comando.ExecuteNonQuery()
                        End Using
                    End Using
                    IDCorrente = 0
                    CellaSelezionata = False
                    SvuotaCampiFilo()
                    DisabilitaCampiFilo()
                    CaricaDatiGriglia()
                    DeselezionaLibFiloDataGridView()
                    NotificaFiloToolStripStatusLabel.Text = "Tutti i record della libreria fili sono stati eliminati."
                    NotificaFiliLabel.Text = "Libreria fili svuotata..."
                Catch ex As Exception
                    NotificaFiloToolStripStatusLabel.Text = "Errore durante la pulizia della libreria fili."
                    MessageBox.Show("Errore durante la pulizia: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub
    ' Blocco 6: Ricerca, Aiuto, Stampa
    '----------------------------------
    ' --- RICERCA E AIUTO ---
    Private Sub RicercaFiloToolStripButton_Click(sender As Object, e As EventArgs) Handles RicercaFiloToolStripButton.Click
        NotificaFiloToolStripStatusLabel.Text = "Funzione ricerca fili richiamata."
        MessageBox.Show("La finestra di ricerca dedicata per i fili verrà collegata al completamento dei moduli di ricerca.", "Ricerca Fili", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub AiutoToolStripButton_Click(sender As Object, e As EventArgs) Handles AiutoToolStripButton.Click
        NotificaFiloToolStripStatusLabel.Text = "Guida rapida Libreria Fili visualizzata."
        MessageBox.Show(
            "Libreria Fili (unità in mm):" & vbCrLf &
            "• Nuovo / Modifica / Salva / Elimina: gestisce i record nella tabella LibFilo." & vbCrLf &
            "• Sup. Est. (mm²): calcolata automaticamente dal Diametro Esterno." & vbCrLf &
            "• Lunghezza Filo: espressa in mm (valore tipico di riserva in scatola: 100 mm)." & vbCrLf &
            "• Esporta / Importa DB: salva o ripristina i dati in formato XML.",
            "Guida Libreria Fili",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub

    ' --- STAMPA ELEMENTO SELEZIONATO ---
    Private Sub StampaReportDaSelezioneToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StampaReportDaSelezioneToolStripMenuItem.Click
        If LibFiloDataGridView.CurrentRow IsNot Nothing AndAlso CellaSelezionata Then
            Dim dt As New DataTable()
            dt.Columns.Add("TipoFilo", GetType(String))
            dt.Columns.Add("Sezione", GetType(Decimal))
            dt.Columns.Add("DiametroEsterno", GetType(Decimal))
            dt.Columns.Add("LunghezzaFilo", GetType(Decimal))
            dt.Columns.Add("Colore", GetType(String))
            dt.Columns.Add("SupEstFilo", GetType(Decimal))
            dt.Columns.Add("NoteColore", GetType(String))
            dt.Columns.Add("Note", GetType(String))

            Dim row As DataRow = dt.NewRow()
            row("TipoFilo") = If(LibFiloDataGridView.CurrentRow.Cells("TipoFilo").Value IsNot DBNull.Value, LibFiloDataGridView.CurrentRow.Cells("TipoFilo").Value.ToString(), "")
            row("Sezione") = ConvertiInDecimale(LibFiloDataGridView.CurrentRow.Cells("Sezione").Value?.ToString())
            row("DiametroEsterno") = ConvertiInDecimale(LibFiloDataGridView.CurrentRow.Cells("DiametroEsterno").Value?.ToString())
            row("LunghezzaFilo") = ConvertiInDecimale(LibFiloDataGridView.CurrentRow.Cells("LunghezzaFilo").Value?.ToString())
            row("Colore") = If(LibFiloDataGridView.CurrentRow.Cells("Colore").Value IsNot DBNull.Value, LibFiloDataGridView.CurrentRow.Cells("Colore").Value.ToString(), "")
            row("SupEstFilo") = ConvertiInDecimale(LibFiloDataGridView.CurrentRow.Cells("SupEstFilo").Value?.ToString())
            row("NoteColore") = If(LibFiloDataGridView.CurrentRow.Cells("NoteColore").Value IsNot DBNull.Value, LibFiloDataGridView.CurrentRow.Cells("NoteColore").Value.ToString(), "")
            row("Note") = If(LibFiloDataGridView.CurrentRow.Cells("Note").Value IsNot DBNull.Value, LibFiloDataGridView.CurrentRow.Cells("Note").Value.ToString(), "")
            dt.Rows.Add(row)

            Dim frm As New FormStampa()
            frm.ModalitaStampa = "SINGOLO_FILO"
            frm.DatiDaStampare = dt
            frm.ShowDialog()
            NotificaFiloToolStripStatusLabel.Text = "Anteprima stampa singolo filo aperta."
        Else
            MessageBox.Show("Seleziona prima un filo dalla lista per poterlo stampare.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' --- STAMPA TUTTI GLI ELEMENTI ---
    Private Sub StampaReportElemntiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StampaReportElemntiToolStripMenuItem.Click
        Dim dt As DataTable = Nothing

        If TypeOf LibFiloDataGridView.DataSource Is BindingSource Then
            dt = CType(CType(LibFiloDataGridView.DataSource, BindingSource).DataSource, DataTable)
        ElseIf TypeOf LibFiloDataGridView.DataSource Is DataTable Then
            dt = CType(LibFiloDataGridView.DataSource, DataTable)
        End If

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim frm As New FormStampa()
            frm.ModalitaStampa = "GRUPPI_FILO"
            frm.DatiDaStampare = dt
            frm.ShowDialog()
            NotificaFiloToolStripStatusLabel.Text = "Anteprima stampa elenco fili aperta."
        Else
            MessageBox.Show("Non ci sono dati da stampare.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class