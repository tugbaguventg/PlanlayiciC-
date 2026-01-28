<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form, bileşen listesini temizlemeyi bırakmayı geçersiz kılar.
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

    'Windows Form Tasarımcısı tarafından gerektirilir
    Private components As System.ComponentModel.IContainer

    'NOT: Aşağıdaki yordam Windows Form Tasarımcısı için gereklidir
    'Windows Form Tasarımcısı kullanılarak değiştirilebilir.  
    'Kod düzenleyicisini kullanarak değiştirmeyin.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.mcDatePicker = New System.Windows.Forms.MonthCalendar()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtTask = New System.Windows.Forms.TextBox()
        Me.BtnAddTask1 = New System.Windows.Forms.Button()
        Me.BtnRemoveTask1 = New System.Windows.Forms.Button()
        Me.Görevler = New System.Windows.Forms.ListBox()
        Me.Yapılacaklar = New System.Windows.Forms.ListBox()
        Me.Tamamlananlar = New System.Windows.Forms.ListBox()
        Me.TxtTaskGroup2 = New System.Windows.Forms.TextBox()
        Me.BtnAddTaskGroup2 = New System.Windows.Forms.Button()
        Me.BtnMarkCompleted = New System.Windows.Forms.Button()
        Me.BtnUndoTask = New System.Windows.Forms.Button()
        Me.chkHours = New System.Windows.Forms.CheckBox()
        Me.chkMinutes = New System.Windows.Forms.CheckBox()
        Me.chkSeconds = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDuration = New System.Windows.Forms.TextBox()
        Me.BtnStartTimer = New System.Windows.Forms.Button()
        Me.BtnResetTimer = New System.Windows.Forms.Button()
        Me.BtnStopTimer = New System.Windows.Forms.Button()
        Me.BtnResumeTimer = New System.Windows.Forms.Button()
        Me.LabelDate = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.LblTimer = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Purple
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(15, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "TO DO LİST"
        '
        'mcDatePicker
        '
        Me.mcDatePicker.BackColor = System.Drawing.SystemColors.Window
        Me.mcDatePicker.Location = New System.Drawing.Point(18, 43)
        Me.mcDatePicker.Name = "mcDatePicker"
        Me.mcDatePicker.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Monotype Corsiva", 10.2!, CType(((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic) _
                Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(14, 259)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(143, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Yapılacak işi girin:"
        '
        'TxtTask
        '
        Me.TxtTask.Location = New System.Drawing.Point(183, 257)
        Me.TxtTask.Name = "TxtTask"
        Me.TxtTask.Size = New System.Drawing.Size(135, 22)
        Me.TxtTask.TabIndex = 3
        '
        'BtnAddTask1
        '
        Me.BtnAddTask1.Font = New System.Drawing.Font("Monotype Corsiva", 7.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.BtnAddTask1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BtnAddTask1.Location = New System.Drawing.Point(12, 305)
        Me.BtnAddTask1.Name = "BtnAddTask1"
        Me.BtnAddTask1.Size = New System.Drawing.Size(87, 25)
        Me.BtnAddTask1.TabIndex = 4
        Me.BtnAddTask1.Text = "görev ekle"
        Me.BtnAddTask1.UseVisualStyleBackColor = True
        '
        'BtnRemoveTask1
        '
        Me.BtnRemoveTask1.Font = New System.Drawing.Font("Monotype Corsiva", 7.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnRemoveTask1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BtnRemoveTask1.Location = New System.Drawing.Point(12, 336)
        Me.BtnRemoveTask1.Name = "BtnRemoveTask1"
        Me.BtnRemoveTask1.Size = New System.Drawing.Size(87, 28)
        Me.BtnRemoveTask1.TabIndex = 5
        Me.BtnRemoveTask1.Text = "görev sil"
        Me.BtnRemoveTask1.UseVisualStyleBackColor = True
        '
        'Görevler
        '
        Me.Görevler.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Görevler.Font = New System.Drawing.Font("MV Boli", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Görevler.ForeColor = System.Drawing.Color.Maroon
        Me.Görevler.FormattingEnabled = True
        Me.Görevler.ItemHeight = 22
        Me.Görevler.Location = New System.Drawing.Point(115, 324)
        Me.Görevler.Name = "Görevler"
        Me.Görevler.Size = New System.Drawing.Size(256, 114)
        Me.Görevler.TabIndex = 6
        '
        'Yapılacaklar
        '
        Me.Yapılacaklar.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Yapılacaklar.Font = New System.Drawing.Font("MV Boli", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Yapılacaklar.ForeColor = System.Drawing.Color.Maroon
        Me.Yapılacaklar.FormattingEnabled = True
        Me.Yapılacaklar.ItemHeight = 22
        Me.Yapılacaklar.Location = New System.Drawing.Point(493, 74)
        Me.Yapılacaklar.Name = "Yapılacaklar"
        Me.Yapılacaklar.Size = New System.Drawing.Size(139, 136)
        Me.Yapılacaklar.TabIndex = 7
        '
        'Tamamlananlar
        '
        Me.Tamamlananlar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Tamamlananlar.Font = New System.Drawing.Font("MV Boli", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tamamlananlar.ForeColor = System.Drawing.Color.Maroon
        Me.Tamamlananlar.FormattingEnabled = True
        Me.Tamamlananlar.ItemHeight = 22
        Me.Tamamlananlar.Location = New System.Drawing.Point(645, 74)
        Me.Tamamlananlar.Name = "Tamamlananlar"
        Me.Tamamlananlar.Size = New System.Drawing.Size(150, 136)
        Me.Tamamlananlar.TabIndex = 8
        '
        'TxtTaskGroup2
        '
        Me.TxtTaskGroup2.Location = New System.Drawing.Point(372, 77)
        Me.TxtTaskGroup2.Name = "TxtTaskGroup2"
        Me.TxtTaskGroup2.Size = New System.Drawing.Size(103, 22)
        Me.TxtTaskGroup2.TabIndex = 9
        '
        'BtnAddTaskGroup2
        '
        Me.BtnAddTaskGroup2.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.BtnAddTaskGroup2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BtnAddTaskGroup2.Location = New System.Drawing.Point(382, 105)
        Me.BtnAddTaskGroup2.Name = "BtnAddTaskGroup2"
        Me.BtnAddTaskGroup2.Size = New System.Drawing.Size(75, 23)
        Me.BtnAddTaskGroup2.TabIndex = 10
        Me.BtnAddTaskGroup2.Text = "EKLE"
        Me.BtnAddTaskGroup2.UseVisualStyleBackColor = True
        '
        'BtnMarkCompleted
        '
        Me.BtnMarkCompleted.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnMarkCompleted.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnMarkCompleted.Location = New System.Drawing.Point(531, 216)
        Me.BtnMarkCompleted.Name = "BtnMarkCompleted"
        Me.BtnMarkCompleted.Size = New System.Drawing.Size(108, 34)
        Me.BtnMarkCompleted.TabIndex = 11
        Me.BtnMarkCompleted.Text = "Tamamlandı"
        Me.BtnMarkCompleted.UseVisualStyleBackColor = True
        '
        'BtnUndoTask
        '
        Me.BtnUndoTask.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnUndoTask.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnUndoTask.Location = New System.Drawing.Point(645, 216)
        Me.BtnUndoTask.Name = "BtnUndoTask"
        Me.BtnUndoTask.Size = New System.Drawing.Size(99, 34)
        Me.BtnUndoTask.TabIndex = 12
        Me.BtnUndoTask.Text = "Geri Al"
        Me.BtnUndoTask.UseVisualStyleBackColor = True
        '
        'chkHours
        '
        Me.chkHours.AutoSize = True
        Me.chkHours.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkHours.ForeColor = System.Drawing.Color.Maroon
        Me.chkHours.Location = New System.Drawing.Point(442, 280)
        Me.chkHours.Name = "chkHours"
        Me.chkHours.Size = New System.Drawing.Size(66, 24)
        Me.chkHours.TabIndex = 13
        Me.chkHours.Text = "Saat"
        Me.chkHours.UseVisualStyleBackColor = True
        '
        'chkMinutes
        '
        Me.chkMinutes.AutoSize = True
        Me.chkMinutes.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMinutes.ForeColor = System.Drawing.Color.Maroon
        Me.chkMinutes.Location = New System.Drawing.Point(442, 310)
        Me.chkMinutes.Name = "chkMinutes"
        Me.chkMinutes.Size = New System.Drawing.Size(79, 24)
        Me.chkMinutes.TabIndex = 14
        Me.chkMinutes.Text = "Dakika"
        Me.chkMinutes.UseVisualStyleBackColor = True
        '
        'chkSeconds
        '
        Me.chkSeconds.AutoSize = True
        Me.chkSeconds.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSeconds.ForeColor = System.Drawing.Color.Maroon
        Me.chkSeconds.Location = New System.Drawing.Point(442, 340)
        Me.chkSeconds.Name = "chkSeconds"
        Me.chkSeconds.Size = New System.Drawing.Size(80, 24)
        Me.chkSeconds.TabIndex = 15
        Me.chkSeconds.Text = "Saniye"
        Me.chkSeconds.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Monotype Corsiva", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.Label3.Location = New System.Drawing.Point(432, 258)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 20)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Süre tipini seçin."
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.Label4.Location = New System.Drawing.Point(433, 375)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 17)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Süreyi girin:"
        '
        'txtDuration
        '
        Me.txtDuration.Location = New System.Drawing.Point(531, 367)
        Me.txtDuration.Name = "txtDuration"
        Me.txtDuration.Size = New System.Drawing.Size(101, 22)
        Me.txtDuration.TabIndex = 18
        '
        'BtnStartTimer
        '
        Me.BtnStartTimer.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnStartTimer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnStartTimer.Location = New System.Drawing.Point(436, 395)
        Me.BtnStartTimer.Name = "BtnStartTimer"
        Me.BtnStartTimer.Size = New System.Drawing.Size(75, 23)
        Me.BtnStartTimer.TabIndex = 19
        Me.BtnStartTimer.Text = "Başlat"
        Me.BtnStartTimer.UseVisualStyleBackColor = True
        '
        'BtnResetTimer
        '
        Me.BtnResetTimer.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.BtnResetTimer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnResetTimer.Location = New System.Drawing.Point(520, 395)
        Me.BtnResetTimer.Name = "BtnResetTimer"
        Me.BtnResetTimer.Size = New System.Drawing.Size(75, 23)
        Me.BtnResetTimer.TabIndex = 20
        Me.BtnResetTimer.Text = "Sıfırla"
        Me.BtnResetTimer.UseVisualStyleBackColor = True
        '
        'BtnStopTimer
        '
        Me.BtnStopTimer.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnStopTimer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnStopTimer.Location = New System.Drawing.Point(601, 395)
        Me.BtnStopTimer.Name = "BtnStopTimer"
        Me.BtnStopTimer.Size = New System.Drawing.Size(75, 23)
        Me.BtnStopTimer.TabIndex = 21
        Me.BtnStopTimer.Text = "Durdur"
        Me.BtnStopTimer.UseVisualStyleBackColor = True
        '
        'BtnResumeTimer
        '
        Me.BtnResumeTimer.Font = New System.Drawing.Font("Monotype Corsiva", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.BtnResumeTimer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtnResumeTimer.Location = New System.Drawing.Point(683, 395)
        Me.BtnResumeTimer.Name = "BtnResumeTimer"
        Me.BtnResumeTimer.Size = New System.Drawing.Size(75, 23)
        Me.BtnResumeTimer.TabIndex = 22
        Me.BtnResumeTimer.Text = "Devam Ettir"
        Me.BtnResumeTimer.UseVisualStyleBackColor = True
        '
        'LabelDate
        '
        Me.LabelDate.AutoSize = True
        Me.LabelDate.Font = New System.Drawing.Font("Segoe Print", 10.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.LabelDate.ForeColor = System.Drawing.Color.Purple
        Me.LabelDate.Location = New System.Drawing.Point(199, 7)
        Me.LabelDate.Name = "LabelDate"
        Me.LabelDate.Size = New System.Drawing.Size(208, 31)
        Me.LabelDate.TabIndex = 23
        Me.LabelDate.Text = "Günün Tarih ve Saati"
        '
        'Timer1
        '
        '
        'Timer2
        '
        '
        'LblTimer
        '
        Me.LblTimer.AutoSize = True
        Me.LblTimer.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.LblTimer.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.LblTimer.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.LblTimer.Location = New System.Drawing.Point(580, 336)
        Me.LblTimer.Name = "LblTimer"
        Me.LblTimer.Size = New System.Drawing.Size(106, 20)
        Me.LblTimer.TabIndex = 24
        Me.LblTimer.Text = "Kronometre"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label5.Font = New System.Drawing.Font("Monotype Corsiva", 10.2!, CType(((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic) _
                Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.Label5.Location = New System.Drawing.Point(378, 54)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 20)
        Me.Label5.TabIndex = 25
        Me.Label5.Text = "Görev Ekle"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("MV Boli", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(179, 299)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(107, 22)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "GÖREVLER"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("MV Boli", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Maroon
        Me.Label7.Location = New System.Drawing.Point(497, 43)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(98, 20)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "Yapılacaklar"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("MV Boli", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Maroon
        Me.Label8.Location = New System.Drawing.Point(641, 43)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(123, 20)
        Me.Label8.TabIndex = 28
        Me.Label8.Text = "Tamamlananlar"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.LblTimer)
        Me.Controls.Add(Me.LabelDate)
        Me.Controls.Add(Me.BtnResumeTimer)
        Me.Controls.Add(Me.BtnStopTimer)
        Me.Controls.Add(Me.BtnResetTimer)
        Me.Controls.Add(Me.BtnStartTimer)
        Me.Controls.Add(Me.txtDuration)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.chkSeconds)
        Me.Controls.Add(Me.chkMinutes)
        Me.Controls.Add(Me.chkHours)
        Me.Controls.Add(Me.BtnUndoTask)
        Me.Controls.Add(Me.BtnMarkCompleted)
        Me.Controls.Add(Me.BtnAddTaskGroup2)
        Me.Controls.Add(Me.TxtTaskGroup2)
        Me.Controls.Add(Me.Tamamlananlar)
        Me.Controls.Add(Me.Yapılacaklar)
        Me.Controls.Add(Me.Görevler)
        Me.Controls.Add(Me.BtnRemoveTask1)
        Me.Controls.Add(Me.BtnAddTask1)
        Me.Controls.Add(Me.TxtTask)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.mcDatePicker)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents mcDatePicker As MonthCalendar
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtTask As TextBox
    Friend WithEvents BtnAddTask1 As Button
    Friend WithEvents BtnRemoveTask1 As Button
    Friend WithEvents Görevler As ListBox
    Friend WithEvents Yapılacaklar As ListBox
    Friend WithEvents Tamamlananlar As ListBox
    Friend WithEvents TxtTaskGroup2 As TextBox
    Friend WithEvents BtnAddTaskGroup2 As Button
    Friend WithEvents BtnMarkCompleted As Button
    Friend WithEvents BtnUndoTask As Button
    Friend WithEvents chkHours As CheckBox
    Friend WithEvents chkMinutes As CheckBox
    Friend WithEvents chkSeconds As CheckBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents BtnStartTimer As Button
    Friend WithEvents BtnResetTimer As Button
    Friend WithEvents BtnStopTimer As Button
    Friend WithEvents BtnResumeTimer As Button
    Friend WithEvents LabelDate As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Timer2 As Timer
    Friend WithEvents LblTimer As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
End Class
