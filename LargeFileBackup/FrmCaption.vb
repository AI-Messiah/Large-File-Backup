Public Class FrmCaption

    Dim count As Int16 = 0
    Dim cancnt As Boolean = True

    Private Sub SetClientSize(desiredClientWidth As Integer, desiredClientHeight As Integer)
        ' Temporarily set to known size to get the frame difference
        Me.Size = New Size(300, 300)

        ' Calculate the difference between Size and ClientSize
        Dim widthDiff As Integer = Me.Width - Me.ClientSize.Width
        Dim heightDiff As Integer = Me.Height - Me.ClientSize.Height

        ' Now set the Size so that ClientSize becomes what we want
        Me.Size = New Size(desiredClientWidth + widthDiff, desiredClientHeight + heightDiff)
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If cancnt Then
            If count >= 20 Then
                Dim frm1 As New FrmMain
                Me.Hide()
                frm1.Show()
                cancnt = False
            End If
            count += 1
        End If
    End Sub

    Private Sub FrmCaption_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetClientSize(900, 600)
    End Sub
End Class
