Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Media
Public Class FrmMain

    Dim DVDDrive As String = ""
    Dim Mode As Int16 = -1
    Dim LargeFilePath As String = ""
    Dim lastDriveCount As Integer = 0
    Dim startClicked As Boolean = False
    Dim driveReadyLater As Boolean = False
    Dim fileNum As Int16 = 0
    Dim sourceData As Byte()
    Dim bytesWritten As Long = 0
    Dim fileSize As Long
    Dim promptMes As Boolean = False
    Dim progress As Int16 = 0
    Dim errorMessage As String = ""
    Dim setStart As Boolean = False
    Dim flashStart As Boolean = False
    Dim flashSig As Boolean = True
    Dim playcnt As Int16 = 0
    Dim defcol As Color
    Private Sub UpdateDriveList()
        Dim drives() As DriveInfo = DriveInfo.GetDrives()

        ' Clear ComboBox
        comboDrives.Items.Clear()

        ' Add drive names
        For Each drive As DriveInfo In drives
            If drive.IsReady Then
                comboDrives.Items.Add($"{drive.Name} ({drive.VolumeLabel})")
            Else
                comboDrives.Items.Add($"{drive.Name} (Not Ready)")
            End If
        Next

        ' Select first item if available
        If comboDrives.Items.Count > 0 Then
            comboDrives.SelectedIndex = 0
        End If

        lastDriveCount = drives.Count
    End Sub

    Private Function IsDriveReady(driveLetter As String) As Boolean
        Try
            Dim drive As New DriveInfo(driveLetter)
            Return drive.IsReady
        Catch ex As Exception
            ' Invalid drive letter or inaccessible
            Return False
        End Try
    End Function

    Private Function IsDisk() As Boolean
        If Mode = 0 Then
            Dim result As DialogResult = MessageBox.Show(
                    "Is the disk in drive the one you want to save to?",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
            Return result = DialogResult.Yes
        Else
            Dim result As DialogResult = MessageBox.Show(
                    "Is the disk in drive the one you want to load from?",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
            Return result = DialogResult.Yes
        End If
    End Function

    Private Function GetFileName(num As Int16) As String
        num = num Mod 100
        Dim dig1 As Int16 = num Mod 10
        Dim dig2 As Int16 = num / 10
        Return "File" + Chr(dig2 + 48) + Chr(dig1 + 48) + ".bin"
    End Function

    Private Sub resetAll()
        DVDDrive = ""
        Mode = -1
        LargeFilePath = ""
        fileNum = 0
        bytesWritten = 0
        progress = 0
        BtnBack.BackColor = defcol
        BtnRest.BackColor = defcol
        BtnBack.Enabled = True
        BtnRest.Enabled = True
        BtnStar.Enabled = False
        BtnSele.Enabled = True
        BtnStar.Text = "Start"
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        If Mode = 0 Then
            Try
                If File.Exists(LargeFilePath) Or fileNum > 0 Then
                    If fileNum = 0 Then
                        Dim exeFolder As String = Application.StartupPath
                        Dim targetFolder As String = DVDDrive + "BackupApp\"

                        ' Make sure target folder exists
                        If Not Directory.Exists(targetFolder) Then
                            Directory.CreateDirectory(targetFolder)
                        End If

                        ' Copy all files
                        For Each filePath As String In Directory.GetFiles(exeFolder)
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim destPath As String = Path.Combine(targetFolder, fileName)

                            File.Copy(filePath, destPath, True) ' True = overwrite
                        Next


                        Dim info As New FileInfo(LargeFilePath)
                        fileSize = info.Length


                    End If
                    Using fs1 As New FileStream(LargeFilePath, FileMode.Open, FileAccess.Read)
                        Using reader As New BinaryReader(fs1, Encoding.UTF8)
                            Using fs As New FileStream(DVDDrive + GetFileName(fileNum), FileMode.Create, FileAccess.Write)
                                Using writer As New BinaryWriter(fs, Encoding.UTF8)
                                    If fileNum = 0 Then writer.Write(fileSize)

                                    Dim drive As New DriveInfo(DVDDrive)
                                    Dim freeSpaceBytes As Long = drive.TotalFreeSpace
                                    Dim format As String = drive.DriveFormat.ToUpperInvariant()



                                    freeSpaceBytes -= 1024
                                    Dim bytesIter As Long = 0
                                    Dim bufferSize As Integer = 65536 ' one DVD sector
                                    Dim buffer(bufferSize - 1) As Byte
                                    Dim fatSize As Long = 4294902784L
                                    While (bytesWritten < fileSize And bytesIter < freeSpaceBytes)

                                        Dim bytesToRead As Integer = Math.Min(bufferSize, Math.Min(fileSize - bytesWritten, freeSpaceBytes - bytesIter))
                                        If format = "FAT32" Then bytesToRead = Math.Min(bytesToRead, fatSize - bytesIter)

                                        Dim readCount As Integer = reader.Read(buffer, 0, bytesToRead)

                                        ' Write the chunk
                                        writer.Write(buffer, 0, readCount)
                                        If readCount = 0 Then Exit While
                                        ' Update counters
                                        bytesWritten += readCount
                                        bytesIter += readCount

                                        ' Update progress bar every sector
                                        progress = CInt(100 * CSng(bytesWritten) / CSng(fileSize))
                                    End While

                                End Using
                            End Using
                        End Using
                    End Using
                    fileNum += 1
                    If bytesWritten >= fileSize Then
                        Mode = 2
                        promptMes = True
                    Else
                        setStart = True
                    End If
                Else
                    promptMes = True
                End If
            Catch ex As UnauthorizedAccessException
                errorMessage = "Access denied: " & ex.Message
                Mode = 3
                promptMes = True
            Catch ex As DirectoryNotFoundException
                errorMessage = "The specified path was not found."
                Mode = 3
                promptMes = True
            Catch ex As DriveNotFoundException
                errorMessage = "The specified drive is not available."
                Mode = 3
                promptMes = True
            Catch ex As IOException
                errorMessage = "I/O error while writing the file: " & ex.Message
                Mode = 3
                promptMes = True
            Catch ex As Exception
                errorMessage = "Unexpected error: " & ex.Message
                Mode = 3
                promptMes = True
            End Try
        Else
            Try
                If File.Exists(DVDDrive + GetFileName(fileNum)) Then

                    Using fs As New FileStream(DVDDrive + GetFileName(fileNum), FileMode.Open, FileAccess.Read)
                        Using reader As New BinaryReader(fs, Encoding.UTF8)
                            Dim mode As FileMode = If(fileNum = 0, FileMode.Create, FileMode.Append)
                            Using fs1 As New FileStream(LargeFilePath, mode, FileAccess.Write)
                                Using writer As New BinaryWriter(fs1, Encoding.UTF8)

                                    Dim info As New FileInfo(DVDDrive + GetFileName(fileNum))
                                    Dim storSize As Long = info.Length
                                    If fileNum = 0 Then
                                        fileSize = reader.ReadInt64()
                                    End If
                                    Dim bytesIter As Long = 0
                                    Dim bufferSize As Integer = 65536 ' one DVD sector
                                    Dim buffer(bufferSize - 1) As Byte
                                    While (bytesWritten < fileSize And bytesIter < storSize)
                                        Dim bytesToRead As Integer = Math.Min(bufferSize, Math.Min(fileSize - bytesWritten, storSize - bytesIter))

                                        ' Read from source DVD file
                                        Dim readCount As Integer = reader.Read(buffer, 0, bytesToRead)

                                        ' If nothing read, break
                                        If readCount = 0 Then Exit While

                                        ' Write to destination file
                                        writer.Write(buffer, 0, readCount)

                                        ' Update counters
                                        bytesWritten += readCount
                                        bytesIter += readCount

                                        ' Progress update
                                        progress = CInt(100 * CSng(bytesWritten) / CSng(fileSize))
                                    End While
                                End Using
                            End Using
                        End Using
                    End Using
                    fileNum += 1
                    If bytesWritten >= fileSize Then
                        Mode = 2
                        promptMes = True
                    Else
                        setStart = True
                    End If
                Else
                    promptMes = True
                End If
            Catch ex As UnauthorizedAccessException
                errorMessage = "Access denied: " & ex.Message
                Mode = 3
                promptMes = True
            Catch ex As DirectoryNotFoundException
                errorMessage = "The specified path was not found."
                Mode = 3
                promptMes = True
            Catch ex As DriveNotFoundException
                errorMessage = "The specified drive is not available."
                Mode = 3
                promptMes = True
            Catch ex As IOException
                errorMessage = "I/O error while writing the file: " & ex.Message
                Mode = 3
                promptMes = True
            Catch ex As Exception
                errorMessage = "Unexpected error: " & ex.Message
                Mode = 3
                promptMes = True
            End Try
        End If
    End Sub
    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateDriveList()
        Me.Focus()
        defcol = SystemColors.Control
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Dim result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True ' Prevents the form from closing
        Else
            Application.Exit()
        End If
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        BtnBack.BackColor = Color.LightBlue
        BtnRest.BackColor = defcol
        BtnRest.FlatStyle = FlatStyle.Flat
        Mode = 0
        ' Handle Option A logic
    End Sub

    Private Sub BtnRest_Click(sender As Object, e As EventArgs) Handles BtnRest.Click
        BtnRest.BackColor = Color.LightBlue
        BtnBack.BackColor = defcol
        BtnBack.FlatStyle = FlatStyle.Flat
        Mode = 1
        ' Handle Option B logic
    End Sub

    Private Sub BtnSel_Click(sender As Object, e As EventArgs) Handles BtnSele.Click
        If Mode = -1 Then
            MessageBox.Show("Would you like to BackUp or Restore?")
        Else
            If Mode = 0 Then
                Dim openDialog As New OpenFileDialog()
                openDialog.Title = "Open a File"
                openDialog.Filter = "Disk Image Files (*.iso)|*.iso|All Files (*.*)|*.*"

                openDialog.FileName = "" ' Clear previous selection

                If openDialog.ShowDialog() = DialogResult.OK Then
                    Dim selectedPath As String = openDialog.FileName
                    LargeFilePath = selectedPath
                End If
            Else
                Dim saveDialog As New SaveFileDialog()
                saveDialog.Title = "Save Your File"
                saveDialog.Filter = "Disk Image Files (*.iso)|*.iso|All Files (*.*)|*.*"


                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Dim selectedPath As String = saveDialog.FileName
                    LargeFilePath = selectedPath
                End If
            End If
            If LargeFilePath <> "" Then
                BtnBack.Enabled = False
                BtnRest.Enabled = False
                BtnStar.Enabled = True
                BtnSele.Enabled = False
            End If
        End If
    End Sub

    Private Sub BtnStar_Click(sender As Object, e As EventArgs) Handles BtnStar.Click
        If DVDDrive = "" Then
            MessageBox.Show("No drive selected")
            Return
        End If
        If IsDriveReady(DVDDrive) Then
            If IsDisk() And Not BackgroundWorker1.IsBusy Then BackgroundWorker1.RunWorkerAsync()
        Else
            driveReadyLater = True
        End If
        BtnStar.Enabled = False
        BtnStar.BackColor = defcol
        BtnStar.FlatStyle = FlatStyle.Flat
        flashStart = False
    End Sub
    Private Sub comboDrives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboDrives.SelectedIndexChanged
        Dim selectedText As String = comboDrives.SelectedItem.ToString()
        Dim selectedDrive As String = selectedText.Split(" "c)(0) ' e.g., "C:\"

        DVDDrive = selectedDrive
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim currentDrives = DriveInfo.GetDrives()
        If currentDrives.Length <> lastDriveCount Then
            UpdateDriveList()
        End If
        If driveReadyLater Then
            If IsDriveReady(DVDDrive) Then
                driveReadyLater = False
                If IsDisk() And Not BackgroundWorker1.IsBusy Then
                    BackgroundWorker1.RunWorkerAsync()
                End If
            End If
        End If
        If promptMes Then
            promptMes = False
            If Mode = 0 Then
                MessageBox.Show("Did you delete the file you want to Backup?")
            ElseIf Mode = 1 Then
                MessageBox.Show("Are you sure you have the right disk?")
            ElseIf Mode = 2 Then
                Dim result As DialogResult = MessageBox.Show(
                    "Would you like to continue using this App?" & vbCrLf & "If not this App will close.",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
                If result = DialogResult.Yes Then
                    resetAll()
                Else
                    Application.Exit()
                End If
            Else
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                resetAll()
            End If
        End If
        If setStart Then
            BtnStar.Enabled = True
            setStart = False
            flashStart = True
            BtnStar.Text = "Resume"
            Me.BringToFront()
            Me.Activate()
            Dim player As New SoundPlayer("prompt.wav")
            player.Play()
        End If
        If flashStart Then
            If flashSig Then
                BtnStar.BackColor = Color.LightBlue
            Else
                BtnStar.BackColor = defcol
                BtnStar.FlatStyle = FlatStyle.Flat
            End If
            flashSig = Not flashSig
            If playcnt = 0 Then
                Dim player As New SoundPlayer("prompt.wav")
                player.Play()
            End If
            playcnt = (playcnt + 1) Mod 4
        End If
        ProgressBar1.Value = progress
    End Sub

End Class