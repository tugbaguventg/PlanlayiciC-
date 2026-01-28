Public Class Form1
    Dim timerDuration As TimeSpan
    Dim timerRunning As Boolean = False
    Dim tasks As New List(Of String)
    Dim completedTasks As New List(Of String)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 1000
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        LabelDate.Text = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss")
    End Sub

    ' Görev ekleme
    Private Sub btnAddTask1_Click(sender As Object, e As EventArgs) Handles BtnAddTask1.Click
        If String.IsNullOrWhiteSpace(TxtTask.Text) Then
            MessageBox.Show("Lütfen bir görev girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Görevler.Items.Add($"{mcDatePicker.SelectionRange.Start.ToShortDateString()} - {TxtTask.Text}")
        TxtTask.Clear()
    End Sub

    ' Görev silme
    Private Sub btnRemoveTask1_Click(sender As Object, e As EventArgs) Handles BtnRemoveTask1.Click
        If Görevler.SelectedIndex >= 0 Then
            Görevler.Items.RemoveAt(Görevler.SelectedIndex)
        Else
            MessageBox.Show("Lütfen silmek için bir görev seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' GroupBox2 içinde görev ekleme işlemi
    Private Sub btnAddTaskGroup2_Click(sender As Object, e As EventArgs) Handles BtnAddTaskGroup2.Click
        ' TextBox içindeki görev boş mu kontrol et
        If String.IsNullOrWhiteSpace(TxtTaskGroup2.Text) Then
            MessageBox.Show("Lütfen bir görev yazın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Görevi Yapılacaklar Listesine ekle
        Yapılacaklar.Items.Add(TxtTaskGroup2.Text)

        ' TextBox'ı temizle
        TxtTaskGroup2.Clear()

        ' Kullanıcıya ekleme işlemini bildir
        MessageBox.Show("Görev başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Görevi tamamlandı olarak işaretle
    Private Sub btnMarkCompleted_Click(sender As Object, e As EventArgs) Handles BtnMarkCompleted.Click
        If Yapılacaklar.SelectedIndex >= 0 Then
            Dim selectedTask As String = Yapılacaklar.SelectedItem.ToString()
            Tamamlananlar.Items.Add(selectedTask)
            Yapılacaklar.Items.RemoveAt(Yapılacaklar.SelectedIndex)
        Else
            MessageBox.Show("Lütfen tamamlanacak bir görev seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Geri al
    Private Sub btnUndoTask_Click(sender As Object, e As EventArgs) Handles BtnUndoTask.Click
        If Tamamlananlar.SelectedIndex >= 0 Then
            Dim selectedTask As String = Tamamlananlar.SelectedItem.ToString()
            Yapılacaklar.Items.Add(selectedTask)
            Tamamlananlar.Items.RemoveAt(Tamamlananlar.SelectedIndex)
        Else
            MessageBox.Show("Lütfen geri alınacak bir görev seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Sayaç başlat
    Private Sub btnStartTimer_Click(sender As Object, e As EventArgs) Handles BtnStartTimer.Click
        Dim totalSeconds As Integer = 0
        If chkHours.Checked Then totalSeconds += Convert.ToInt32(txtDuration.Text) * 3600
        If chkMinutes.Checked Then totalSeconds += Convert.ToInt32(txtDuration.Text) * 60
        If chkSeconds.Checked Then totalSeconds += Convert.ToInt32(txtDuration.Text)
        timerDuration = TimeSpan.FromSeconds(totalSeconds)
        Timer2.Start()
        timerRunning = True
    End Sub

    ' Sayaç durdur
    Private Sub btnStopTimer_Click(sender As Object, e As EventArgs) Handles BtnStopTimer.Click
        Timer2.Stop()
        timerRunning = False
    End Sub

    ' Sayaç sıfırla
    Private Sub btnResetTimer_Click(sender As Object, e As EventArgs) Handles BtnResetTimer.Click
        Timer2.Stop()
        lblTimer.Text = "00:00:00"
        timerDuration = TimeSpan.Zero
        timerRunning = False
    End Sub

    ' Sayaç güncelleme
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If timerDuration.TotalSeconds > 0 Then
            timerDuration = timerDuration.Subtract(TimeSpan.FromSeconds(1))
            lblTimer.Text = timerDuration.ToString("hh\:mm\:ss")
        Else
            Timer2.Stop()
            MessageBox.Show("Süre doldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


End Class
