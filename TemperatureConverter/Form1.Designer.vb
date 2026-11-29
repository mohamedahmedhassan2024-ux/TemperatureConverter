<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnConvert = New Button()
        btnClear = New Button()
        cboConvert = New ComboBox()
        lblTitle = New Label()
        lblInput = New Label()
        lblResult = New Label()
        txtInput = New TextBox()
        SuspendLayout()
        ' 
        ' btnConvert
        ' 
        btnConvert.Location = New Point(131, 140)
        btnConvert.Name = "btnConvert"
        btnConvert.Size = New Size(112, 34)
        btnConvert.TabIndex = 0
        btnConvert.Text = "Convert"
        btnConvert.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(519, 140)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(136, 34)
        btnClear.TabIndex = 1
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' cboConvert
        ' 
        cboConvert.AutoCompleteMode = AutoCompleteMode.Append
        cboConvert.AutoCompleteSource = AutoCompleteSource.ListItems
        cboConvert.FormattingEnabled = True
        cboConvert.Items.AddRange(New Object() {"Celsius to Fahrenheit", "Fahrenheit to Celsius", "Celsius to Kelvin", "Kelvin to Celsius", "Fahrenheit to Kelvin", "Kelvin to Fahrenheit"})
        cboConvert.Location = New Point(297, 141)
        cboConvert.Name = "cboConvert"
        cboConvert.Size = New Size(181, 33)
        cboConvert.TabIndex = 2
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(131, 13)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(192, 25)
        lblTitle.TabIndex = 3
        lblTitle.Text = "Temperature Converter"
        ' 
        ' lblInput
        ' 
        lblInput.AutoSize = True
        lblInput.Location = New Point(132, 57)
        lblInput.Name = "lblInput"
        lblInput.Size = New Size(159, 25)
        lblInput.TabIndex = 4
        lblInput.Text = "Enter Temperature:"
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(132, 215)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(63, 25)
        lblResult.TabIndex = 5
        lblResult.Text = "Result:"
        ' 
        ' txtInput
        ' 
        txtInput.Location = New Point(297, 51)
        txtInput.Name = "txtInput"
        txtInput.Size = New Size(138, 31)
        txtInput.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtInput)
        Controls.Add(lblResult)
        Controls.Add(lblInput)
        Controls.Add(lblTitle)
        Controls.Add(cboConvert)
        Controls.Add(btnClear)
        Controls.Add(btnConvert)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnConvert As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents cboConvert As ComboBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblInput As Label
    Friend WithEvents lblResult As Label
    Friend WithEvents txtInput As TextBox

End Class
