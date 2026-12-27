<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormFilo
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormFilo))
        NotificaFiliLabel = New Label()
        FiloToolStrip = New ToolStrip()
        InizioFiloToolStripButton = New ToolStripButton()
        IndietroFiloToolStripButton = New ToolStripButton()
        NavigazioneFiloToolStripLabel = New ToolStripLabel()
        AvantiFiloToolStripButton = New ToolStripButton()
        FineFiloToolStripButton = New ToolStripButton()
        ToolStripSeparator1 = New ToolStripSeparator()
        NuovoFiloToolStripButton = New ToolStripButton()
        SalvaFiloToolStripButton = New ToolStripButton()
        ModificaFiloToolStripButton = New ToolStripButton()
        EliminaFiloToolStripButton = New ToolStripButton()
        ToolStripSeparator2 = New ToolStripSeparator()
        RicercaFiloToolStripButton = New ToolStripButton()
        AnnullaRicercaFiloToolStripButton = New ToolStripButton()
        ToolStripButton11 = New ToolStripDropDownButton()
        StampaReportDaSelezioneToolStripMenuItem = New ToolStripMenuItem()
        StampaReportElemntiToolStripMenuItem = New ToolStripMenuItem()
        ToolStripSeparator3 = New ToolStripSeparator()
        EsportaDBFiloToolStripButton = New ToolStripButton()
        ImportaDBFiloToolStripButton = New ToolStripButton()
        EliminaDBFiloToolStripButton = New ToolStripButton()
        ToolStripSeparator4 = New ToolStripSeparator()
        EsciToolStripButton = New ToolStripButton()
        AiutoToolStripButton = New ToolStripButton()
        NotificaFiloStatusStrip = New StatusStrip()
        NotificaFiloToolStripStatusLabel = New ToolStripStatusLabel()
        NoteFiloTextBox = New TextBox()
        Label1 = New Label()
        SezioneFiloTextBox = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        TipofiloTextBox = New TextBox()
        Label4 = New Label()
        DiametroEsternoFiloTextBox = New TextBox()
        Label5 = New Label()
        LunghezzaFiloTextBox = New TextBox()
        SupEstFiloLabel = New Label()
        Label6 = New Label()
        Label7 = New Label()
        ColoreFiloTextBox = New TextBox()
        Label8 = New Label()
        NoteColoreFiloTextBox = New TextBox()
        LibFiloDataGridView = New DataGridView()
        FiloToolStrip.SuspendLayout()
        NotificaFiloStatusStrip.SuspendLayout()
        CType(LibFiloDataGridView, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' NotificaFiliLabel
        ' 
        NotificaFiliLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        NotificaFiliLabel.BorderStyle = BorderStyle.Fixed3D
        NotificaFiliLabel.Location = New Point(12, 416)
        NotificaFiliLabel.Name = "NotificaFiliLabel"
        NotificaFiliLabel.Size = New Size(776, 45)
        NotificaFiliLabel.TabIndex = 0
        ' 
        ' FiloToolStrip
        ' 
        FiloToolStrip.BackColor = SystemColors.ControlDark
        FiloToolStrip.GripStyle = ToolStripGripStyle.Hidden
        FiloToolStrip.Items.AddRange(New ToolStripItem() {InizioFiloToolStripButton, IndietroFiloToolStripButton, NavigazioneFiloToolStripLabel, AvantiFiloToolStripButton, FineFiloToolStripButton, ToolStripSeparator1, NuovoFiloToolStripButton, SalvaFiloToolStripButton, ModificaFiloToolStripButton, EliminaFiloToolStripButton, ToolStripSeparator2, RicercaFiloToolStripButton, AnnullaRicercaFiloToolStripButton, ToolStripButton11, ToolStripSeparator3, EsportaDBFiloToolStripButton, ImportaDBFiloToolStripButton, EliminaDBFiloToolStripButton, ToolStripSeparator4, EsciToolStripButton, AiutoToolStripButton})
        FiloToolStrip.Location = New Point(0, 0)
        FiloToolStrip.Name = "FiloToolStrip"
        FiloToolStrip.Size = New Size(800, 25)
        FiloToolStrip.TabIndex = 1
        FiloToolStrip.Text = "ToolStrip1"
        ' 
        ' InizioFiloToolStripButton
        ' 
        InizioFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        InizioFiloToolStripButton.Image = CType(resources.GetObject("InizioFiloToolStripButton.Image"), Image)
        InizioFiloToolStripButton.ImageTransparentColor = Color.Magenta
        InizioFiloToolStripButton.Name = "InizioFiloToolStripButton"
        InizioFiloToolStripButton.Size = New Size(23, 22)
        InizioFiloToolStripButton.Text = "Vai all'inizio"
        ' 
        ' IndietroFiloToolStripButton
        ' 
        IndietroFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        IndietroFiloToolStripButton.Image = CType(resources.GetObject("IndietroFiloToolStripButton.Image"), Image)
        IndietroFiloToolStripButton.ImageTransparentColor = Color.Magenta
        IndietroFiloToolStripButton.Name = "IndietroFiloToolStripButton"
        IndietroFiloToolStripButton.Size = New Size(23, 22)
        IndietroFiloToolStripButton.Text = "Vai indietro"
        ' 
        ' NavigazioneFiloToolStripLabel
        ' 
        NavigazioneFiloToolStripLabel.Name = "NavigazioneFiloToolStripLabel"
        NavigazioneFiloToolStripLabel.Size = New Size(12, 22)
        NavigazioneFiloToolStripLabel.Text = "/"
        NavigazioneFiloToolStripLabel.ToolTipText = "Record selezionato"
        ' 
        ' AvantiFiloToolStripButton
        ' 
        AvantiFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        AvantiFiloToolStripButton.Image = CType(resources.GetObject("AvantiFiloToolStripButton.Image"), Image)
        AvantiFiloToolStripButton.ImageTransparentColor = Color.Magenta
        AvantiFiloToolStripButton.Name = "AvantiFiloToolStripButton"
        AvantiFiloToolStripButton.Size = New Size(23, 22)
        AvantiFiloToolStripButton.Text = "ToolStripButton3"
        AvantiFiloToolStripButton.ToolTipText = "Vai avanti"
        ' 
        ' FineFiloToolStripButton
        ' 
        FineFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        FineFiloToolStripButton.Image = CType(resources.GetObject("FineFiloToolStripButton.Image"), Image)
        FineFiloToolStripButton.ImageTransparentColor = Color.Magenta
        FineFiloToolStripButton.Name = "FineFiloToolStripButton"
        FineFiloToolStripButton.Size = New Size(23, 22)
        FineFiloToolStripButton.Text = "ToolStripButton4"
        FineFiloToolStripButton.ToolTipText = "Vai alla fine"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ToolStripSeparator1.Size = New Size(6, 25)
        ' 
        ' NuovoFiloToolStripButton
        ' 
        NuovoFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        NuovoFiloToolStripButton.Image = CType(resources.GetObject("NuovoFiloToolStripButton.Image"), Image)
        NuovoFiloToolStripButton.ImageTransparentColor = Color.Magenta
        NuovoFiloToolStripButton.Name = "NuovoFiloToolStripButton"
        NuovoFiloToolStripButton.Size = New Size(23, 22)
        NuovoFiloToolStripButton.Text = "ToolStripButton5"
        NuovoFiloToolStripButton.ToolTipText = "Nuovo record"
        ' 
        ' SalvaFiloToolStripButton
        ' 
        SalvaFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        SalvaFiloToolStripButton.Image = CType(resources.GetObject("SalvaFiloToolStripButton.Image"), Image)
        SalvaFiloToolStripButton.ImageTransparentColor = Color.Magenta
        SalvaFiloToolStripButton.Name = "SalvaFiloToolStripButton"
        SalvaFiloToolStripButton.Size = New Size(23, 22)
        SalvaFiloToolStripButton.Text = "ToolStripButton6"
        SalvaFiloToolStripButton.ToolTipText = "Salva dati"
        ' 
        ' ModificaFiloToolStripButton
        ' 
        ModificaFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        ModificaFiloToolStripButton.Image = CType(resources.GetObject("ModificaFiloToolStripButton.Image"), Image)
        ModificaFiloToolStripButton.ImageTransparentColor = Color.Magenta
        ModificaFiloToolStripButton.Name = "ModificaFiloToolStripButton"
        ModificaFiloToolStripButton.Size = New Size(23, 22)
        ModificaFiloToolStripButton.Text = "ToolStripButton8"
        ModificaFiloToolStripButton.ToolTipText = "Modifica dati selezionati"
        ' 
        ' EliminaFiloToolStripButton
        ' 
        EliminaFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        EliminaFiloToolStripButton.Image = CType(resources.GetObject("EliminaFiloToolStripButton.Image"), Image)
        EliminaFiloToolStripButton.ImageTransparentColor = Color.Magenta
        EliminaFiloToolStripButton.Name = "EliminaFiloToolStripButton"
        EliminaFiloToolStripButton.Size = New Size(23, 22)
        EliminaFiloToolStripButton.Text = "ToolStripButton7"
        EliminaFiloToolStripButton.ToolTipText = "Elimina dati selezionati"
        ' 
        ' ToolStripSeparator2
        ' 
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ToolStripSeparator2.Size = New Size(6, 25)
        ' 
        ' RicercaFiloToolStripButton
        ' 
        RicercaFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        RicercaFiloToolStripButton.Image = CType(resources.GetObject("RicercaFiloToolStripButton.Image"), Image)
        RicercaFiloToolStripButton.ImageTransparentColor = Color.Magenta
        RicercaFiloToolStripButton.Name = "RicercaFiloToolStripButton"
        RicercaFiloToolStripButton.Size = New Size(23, 22)
        RicercaFiloToolStripButton.Text = "ToolStripButton9"
        RicercaFiloToolStripButton.ToolTipText = "Ricerca dati"
        ' 
        ' AnnullaRicercaFiloToolStripButton
        ' 
        AnnullaRicercaFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        AnnullaRicercaFiloToolStripButton.Image = CType(resources.GetObject("AnnullaRicercaFiloToolStripButton.Image"), Image)
        AnnullaRicercaFiloToolStripButton.ImageTransparentColor = Color.Magenta
        AnnullaRicercaFiloToolStripButton.Name = "AnnullaRicercaFiloToolStripButton"
        AnnullaRicercaFiloToolStripButton.Size = New Size(23, 22)
        AnnullaRicercaFiloToolStripButton.Text = "ToolStripButton10"
        AnnullaRicercaFiloToolStripButton.ToolTipText = "Annulla ricerca"
        ' 
        ' ToolStripButton11
        ' 
        ToolStripButton11.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton11.DropDownItems.AddRange(New ToolStripItem() {StampaReportDaSelezioneToolStripMenuItem, StampaReportElemntiToolStripMenuItem})
        ToolStripButton11.Image = CType(resources.GetObject("ToolStripButton11.Image"), Image)
        ToolStripButton11.ImageTransparentColor = Color.Magenta
        ToolStripButton11.Name = "ToolStripButton11"
        ToolStripButton11.Size = New Size(29, 22)
        ToolStripButton11.Text = "ToolStripButton11"
        ' 
        ' StampaReportDaSelezioneToolStripMenuItem
        ' 
        StampaReportDaSelezioneToolStripMenuItem.Name = "StampaReportDaSelezioneToolStripMenuItem"
        StampaReportDaSelezioneToolStripMenuItem.Size = New Size(219, 22)
        StampaReportDaSelezioneToolStripMenuItem.Text = "Stampa Report da selezione"
        StampaReportDaSelezioneToolStripMenuItem.ToolTipText = "Stampa report da selezione"
        ' 
        ' StampaReportElemntiToolStripMenuItem
        ' 
        StampaReportElemntiToolStripMenuItem.Name = "StampaReportElemntiToolStripMenuItem"
        StampaReportElemntiToolStripMenuItem.Size = New Size(219, 22)
        StampaReportElemntiToolStripMenuItem.Text = "Stampa Report elemnti"
        StampaReportElemntiToolStripMenuItem.ToolTipText = "Stampa report elementi"
        ' 
        ' ToolStripSeparator3
        ' 
        ToolStripSeparator3.Name = "ToolStripSeparator3"
        ToolStripSeparator3.Size = New Size(6, 25)
        ' 
        ' EsportaDBFiloToolStripButton
        ' 
        EsportaDBFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        EsportaDBFiloToolStripButton.Image = CType(resources.GetObject("EsportaDBFiloToolStripButton.Image"), Image)
        EsportaDBFiloToolStripButton.ImageTransparentColor = Color.Magenta
        EsportaDBFiloToolStripButton.Name = "EsportaDBFiloToolStripButton"
        EsportaDBFiloToolStripButton.Size = New Size(23, 22)
        EsportaDBFiloToolStripButton.Text = "ToolStripButton12"
        EsportaDBFiloToolStripButton.ToolTipText = "Esporta Data Base"
        ' 
        ' ImportaDBFiloToolStripButton
        ' 
        ImportaDBFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        ImportaDBFiloToolStripButton.Image = CType(resources.GetObject("ImportaDBFiloToolStripButton.Image"), Image)
        ImportaDBFiloToolStripButton.ImageTransparentColor = Color.Magenta
        ImportaDBFiloToolStripButton.Name = "ImportaDBFiloToolStripButton"
        ImportaDBFiloToolStripButton.Size = New Size(23, 22)
        ImportaDBFiloToolStripButton.Text = "ToolStripButton13"
        ImportaDBFiloToolStripButton.ToolTipText = "Importa Data Base"
        ' 
        ' EliminaDBFiloToolStripButton
        ' 
        EliminaDBFiloToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        EliminaDBFiloToolStripButton.Image = CType(resources.GetObject("EliminaDBFiloToolStripButton.Image"), Image)
        EliminaDBFiloToolStripButton.ImageTransparentColor = Color.Magenta
        EliminaDBFiloToolStripButton.Name = "EliminaDBFiloToolStripButton"
        EliminaDBFiloToolStripButton.Size = New Size(23, 22)
        EliminaDBFiloToolStripButton.Text = "ToolStripButton14"
        EliminaDBFiloToolStripButton.ToolTipText = "Ripulisci Data Base"
        ' 
        ' ToolStripSeparator4
        ' 
        ToolStripSeparator4.Name = "ToolStripSeparator4"
        ToolStripSeparator4.Size = New Size(6, 25)
        ' 
        ' EsciToolStripButton
        ' 
        EsciToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        EsciToolStripButton.Image = CType(resources.GetObject("EsciToolStripButton.Image"), Image)
        EsciToolStripButton.ImageTransparentColor = Color.Magenta
        EsciToolStripButton.Name = "EsciToolStripButton"
        EsciToolStripButton.Size = New Size(23, 22)
        EsciToolStripButton.Text = "ToolStripButton15"
        EsciToolStripButton.ToolTipText = "Chiudi finestra Filo/Cavo"
        ' 
        ' AiutoToolStripButton
        ' 
        AiutoToolStripButton.Alignment = ToolStripItemAlignment.Right
        AiutoToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image
        AiutoToolStripButton.Image = CType(resources.GetObject("AiutoToolStripButton.Image"), Image)
        AiutoToolStripButton.ImageTransparentColor = Color.Magenta
        AiutoToolStripButton.Name = "AiutoToolStripButton"
        AiutoToolStripButton.Size = New Size(23, 22)
        AiutoToolStripButton.Text = "ToolStripButton16"
        AiutoToolStripButton.ToolTipText = "Aiuto Filo/Cavo"
        ' 
        ' NotificaFiloStatusStrip
        ' 
        NotificaFiloStatusStrip.Items.AddRange(New ToolStripItem() {NotificaFiloToolStripStatusLabel})
        NotificaFiloStatusStrip.Location = New Point(0, 470)
        NotificaFiloStatusStrip.Name = "NotificaFiloStatusStrip"
        NotificaFiloStatusStrip.Size = New Size(800, 22)
        NotificaFiloStatusStrip.TabIndex = 2
        NotificaFiloStatusStrip.Text = "StatusStrip1"
        ' 
        ' NotificaFiloToolStripStatusLabel
        ' 
        NotificaFiloToolStripStatusLabel.Image = CType(resources.GetObject("NotificaFiloToolStripStatusLabel.Image"), Image)
        NotificaFiloToolStripStatusLabel.Name = "NotificaFiloToolStripStatusLabel"
        NotificaFiloToolStripStatusLabel.Size = New Size(28, 17)
        NotificaFiloToolStripStatusLabel.Text = "-"
        ' 
        ' NoteFiloTextBox
        ' 
        NoteFiloTextBox.Location = New Point(13, 164)
        NoteFiloTextBox.Multiline = True
        NoteFiloTextBox.Name = "NoteFiloTextBox"
        NoteFiloTextBox.ScrollBars = ScrollBars.Vertical
        NoteFiloTextBox.Size = New Size(775, 66)
        NoteFiloTextBox.TabIndex = 6
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(13, 146)
        Label1.Name = "Label1"
        Label1.Size = New Size(39, 15)
        Label1.TabIndex = 4
        Label1.Text = "Note :"
        ' 
        ' SezioneFiloTextBox
        ' 
        SezioneFiloTextBox.Location = New Point(174, 53)
        SezioneFiloTextBox.Name = "SezioneFiloTextBox"
        SezioneFiloTextBox.Size = New Size(93, 23)
        SezioneFiloTextBox.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(174, 35)
        Label2.Name = "Label2"
        Label2.Size = New Size(93, 15)
        Label2.TabIndex = 6
        Label2.Text = "Sezione (mmq) :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(13, 35)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 7
        Label3.Text = "Tipo Filo :"
        ' 
        ' TipofiloTextBox
        ' 
        TipofiloTextBox.Location = New Point(13, 53)
        TipofiloTextBox.Name = "TipofiloTextBox"
        TipofiloTextBox.Size = New Size(143, 23)
        TipofiloTextBox.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(299, 35)
        Label4.Name = "Label4"
        Label4.Size = New Size(137, 15)
        Label4.TabIndex = 10
        Label4.Text = "Diametro esterno (mm) :"
        ' 
        ' DiametroEsternoFiloTextBox
        ' 
        DiametroEsternoFiloTextBox.Location = New Point(299, 53)
        DiametroEsternoFiloTextBox.Name = "DiametroEsternoFiloTextBox"
        DiametroEsternoFiloTextBox.Size = New Size(137, 23)
        DiametroEsternoFiloTextBox.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(13, 88)
        Label5.Name = "Label5"
        Label5.Size = New Size(157, 15)
        Label5.TabIndex = 12
        Label5.Text = "Superficie occupata (mmq) :"
        ' 
        ' LunghezzaFiloTextBox
        ' 
        LunghezzaFiloTextBox.Location = New Point(458, 53)
        LunghezzaFiloTextBox.Name = "LunghezzaFiloTextBox"
        LunghezzaFiloTextBox.Size = New Size(100, 23)
        LunghezzaFiloTextBox.TabIndex = 4
        LunghezzaFiloTextBox.Text = "100"
        LunghezzaFiloTextBox.TextAlign = HorizontalAlignment.Center
        ' 
        ' SupEstFiloLabel
        ' 
        SupEstFiloLabel.BackColor = SystemColors.Window
        SupEstFiloLabel.BorderStyle = BorderStyle.Fixed3D
        SupEstFiloLabel.Location = New Point(13, 113)
        SupEstFiloLabel.Name = "SupEstFiloLabel"
        SupEstFiloLabel.Size = New Size(143, 23)
        SupEstFiloLabel.TabIndex = 5
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(458, 35)
        Label6.Name = "Label6"
        Label6.Size = New Size(102, 15)
        Label6.TabIndex = 14
        Label6.Text = "Lunghezza (mm) :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(582, 35)
        Label7.Name = "Label7"
        Label7.Size = New Size(48, 15)
        Label7.TabIndex = 16
        Label7.Text = "Colore :"
        ' 
        ' ColoreFiloTextBox
        ' 
        ColoreFiloTextBox.Location = New Point(582, 53)
        ColoreFiloTextBox.Name = "ColoreFiloTextBox"
        ColoreFiloTextBox.Size = New Size(100, 23)
        ColoreFiloTextBox.TabIndex = 15
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(176, 88)
        Label8.Name = "Label8"
        Label8.Size = New Size(77, 15)
        Label8.TabIndex = 17
        Label8.Text = "Note Colore :"
        ' 
        ' NoteColoreFiloTextBox
        ' 
        NoteColoreFiloTextBox.Location = New Point(176, 113)
        NoteColoreFiloTextBox.Name = "NoteColoreFiloTextBox"
        NoteColoreFiloTextBox.ScrollBars = ScrollBars.Vertical
        NoteColoreFiloTextBox.Size = New Size(349, 23)
        NoteColoreFiloTextBox.TabIndex = 18
        ' 
        ' LibFiloDataGridView
        ' 
        LibFiloDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        LibFiloDataGridView.Location = New Point(12, 236)
        LibFiloDataGridView.Name = "LibFiloDataGridView"
        LibFiloDataGridView.Size = New Size(776, 167)
        LibFiloDataGridView.TabIndex = 19
        ' 
        ' FormFilo
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 492)
        Controls.Add(LibFiloDataGridView)
        Controls.Add(Label8)
        Controls.Add(NoteColoreFiloTextBox)
        Controls.Add(Label7)
        Controls.Add(ColoreFiloTextBox)
        Controls.Add(Label6)
        Controls.Add(SupEstFiloLabel)
        Controls.Add(Label5)
        Controls.Add(LunghezzaFiloTextBox)
        Controls.Add(Label4)
        Controls.Add(DiametroEsternoFiloTextBox)
        Controls.Add(TipofiloTextBox)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(SezioneFiloTextBox)
        Controls.Add(Label1)
        Controls.Add(NoteFiloTextBox)
        Controls.Add(NotificaFiloStatusStrip)
        Controls.Add(FiloToolStrip)
        Controls.Add(NotificaFiliLabel)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormFilo"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Filo / Cavo"
        FiloToolStrip.ResumeLayout(False)
        FiloToolStrip.PerformLayout()
        NotificaFiloStatusStrip.ResumeLayout(False)
        NotificaFiloStatusStrip.PerformLayout()
        CType(LibFiloDataGridView, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents NotificaFiliLabel As Label
    Friend WithEvents FiloToolStrip As ToolStrip
    Friend WithEvents NotificaFiloStatusStrip As StatusStrip
    Friend WithEvents NotificaFiloToolStripStatusLabel As ToolStripStatusLabel
    Friend WithEvents NoteFiloTextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents SezioneFiloTextBox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TipofiloTextBox As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents DiametroEsternoFiloTextBox As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents LunghezzaFiloTextBox As TextBox
    Friend WithEvents SupEstFiloLabel As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents InizioFiloToolStripButton As ToolStripButton
    Friend WithEvents IndietroFiloToolStripButton As ToolStripButton
    Friend WithEvents NavigazioneFiloToolStripLabel As ToolStripLabel
    Friend WithEvents AvantiFiloToolStripButton As ToolStripButton
    Friend WithEvents FineFiloToolStripButton As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents NuovoFiloToolStripButton As ToolStripButton
    Friend WithEvents SalvaFiloToolStripButton As ToolStripButton
    Friend WithEvents EliminaFiloToolStripButton As ToolStripButton
    Friend WithEvents ModificaFiloToolStripButton As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents RicercaFiloToolStripButton As ToolStripButton
    Friend WithEvents AnnullaRicercaFiloToolStripButton As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents EsportaDBFiloToolStripButton As ToolStripButton
    Friend WithEvents ImportaDBFiloToolStripButton As ToolStripButton
    Friend WithEvents EliminaDBFiloToolStripButton As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents EsciToolStripButton As ToolStripButton
    Friend WithEvents AiutoToolStripButton As ToolStripButton
    Friend WithEvents Label7 As Label
    Friend WithEvents ColoreFiloTextBox As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents NoteColoreFiloTextBox As TextBox
    Friend WithEvents LibFiloDataGridView As DataGridView
    Friend WithEvents ToolStripButton11 As ToolStripDropDownButton
    Friend WithEvents StampaReportDaSelezioneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StampaReportElemntiToolStripMenuItem As ToolStripMenuItem
End Class
