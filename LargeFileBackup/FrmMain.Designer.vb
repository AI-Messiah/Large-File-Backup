<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        ProgressBar1 = New ProgressBar()
        BtnBack = New Button()
        BtnRest = New Button()
        comboDrives = New ComboBox()
        Label1 = New Label()
        BtnSele = New Button()
        BtnStar = New Button()
        Timer1 = New Timer(components)
        Label2 = New Label()
        NotifyIcon1 = New NotifyIcon(components)
        SuspendLayout()
        ' 
        ' BackgroundWorker1
        ' 
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(12, 426)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(560, 23)
        ProgressBar1.TabIndex = 0
        ' 
        ' BtnBack
        ' 
        BtnBack.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnBack.Location = New Point(12, 12)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(277, 41)
        BtnBack.TabIndex = 1
        BtnBack.Text = "Backup"
        BtnBack.UseVisualStyleBackColor = True
        ' 
        ' BtnRest
        ' 
        BtnRest.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnRest.Location = New Point(300, 12)
        BtnRest.Name = "BtnRest"
        BtnRest.Size = New Size(272, 41)
        BtnRest.TabIndex = 2
        BtnRest.Text = "Restore"
        BtnRest.UseVisualStyleBackColor = True
        ' 
        ' comboDrives
        ' 
        comboDrives.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        comboDrives.FormattingEnabled = True
        comboDrives.Location = New Point(421, 381)
        comboDrives.Name = "comboDrives"
        comboDrives.Size = New Size(152, 29)
        comboDrives.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(421, 343)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 25)
        Label1.TabIndex = 4
        Label1.Text = "DVD Drive"
        ' 
        ' BtnSele
        ' 
        BtnSele.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnSele.Location = New Point(12, 364)
        BtnSele.Name = "BtnSele"
        BtnSele.Size = New Size(152, 47)
        BtnSele.TabIndex = 5
        BtnSele.Text = "Select File"
        BtnSele.UseVisualStyleBackColor = True
        ' 
        ' BtnStar
        ' 
        BtnStar.Enabled = False
        BtnStar.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnStar.Location = New Point(212, 363)
        BtnStar.Name = "BtnStar"
        BtnStar.Size = New Size(152, 47)
        BtnStar.TabIndex = 6
        BtnStar.Text = "Start"
        BtnStar.UseVisualStyleBackColor = True
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 1500
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 151)
        Label2.Name = "Label2"
        Label2.Size = New Size(333, 25)
        Label2.TabIndex = 7
        Label2.Text = "Drive and file path must be accessible."
        ' 
        ' NotifyIcon1
        ' 
        NotifyIcon1.Text = "NotifyIcon1"
        NotifyIcon1.Visible = True
        ' 
        ' FrmMain
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(584, 461)
        Controls.Add(Label2)
        Controls.Add(BtnStar)
        Controls.Add(BtnSele)
        Controls.Add(Label1)
        Controls.Add(comboDrives)
        Controls.Add(BtnRest)
        Controls.Add(BtnBack)
        Controls.Add(ProgressBar1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "FrmMain"
        Text = "Main Form"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents BtnBack As Button
    Friend WithEvents BtnRest As Button
    Friend WithEvents comboDrives As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnSele As Button
    Friend WithEvents BtnStar As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label2 As Label
    Friend WithEvents NotifyIcon1 As NotifyIcon
End Class
