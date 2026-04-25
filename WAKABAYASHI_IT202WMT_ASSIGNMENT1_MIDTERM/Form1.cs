using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WAKABAYASHI_IT202WMT_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool ValidateAllGrades()
        {
            var allTextBoxes = GetAllControls(this).OfType<TextBox>();

            foreach (TextBox txtScore in allTextBoxes)
            {
                if (txtScore.Tag?.ToString() == "Score")
                {
                    string itemName = txtScore.Name.Replace("Score", "Item");
                    TextBox txtItem = allTextBoxes.FirstOrDefault(t => t.Name == itemName);

                    if (string.IsNullOrWhiteSpace(txtScore.Text) && (txtItem == null || string.IsNullOrWhiteSpace(txtItem.Text)))
                        continue;

                    string assignmentName = "Assessment";
                    TableLayoutPanel parentTable = GetParentTable(txtScore);
                    if (parentTable != null)
                    {
                        TableLayoutPanelCellPosition pos = parentTable.GetPositionFromControl(txtScore);
                        Control labelCtrl = parentTable.GetControlFromPosition(0, pos.Row);
                        if (labelCtrl is Label lbl) assignmentName = lbl.Text;
                    }
                    double score = 0;
                    double item = 0;

                    bool isScoreNumeric = double.TryParse(txtScore.Text, out score);
                    bool isItemNumeric = (txtItem != null) && double.TryParse(txtItem.Text, out item);

                    if (!isScoreNumeric)
                    {
                        MessageBox.Show($"Invalid input for {assignmentName} Score. Please enter a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtScore.Focus();
                        return false;
                    }

                    if (!isItemNumeric)
                    {
                        MessageBox.Show($"Invalid input for {assignmentName} Item. Please enter a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtItem?.Focus();
                        return false;
                    }

                    if (score < 0 || item <= 0 || score > item)
                    {
                        string errorMsg = $"Error in {assignmentName}:\n";
                        if (score < 0) errorMsg += "- Score cannot be negative.\n";
                        if (item <= 0) errorMsg += "- Item must be greater than 0.\n";
                        if (score > item) errorMsg += $"- Score cannot exceed the total items ({item}).";

                        MessageBox.Show(errorMsg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtScore.Focus();
                        return false;
                    }
                }
            }
            return true;
        }
        private TableLayoutPanel GetParentTable(Control child)
        {
            Control parent = child.Parent;
            while (parent != null && !(parent is TableLayoutPanel))
            {
                parent = parent.Parent;
            }
            return parent as TableLayoutPanel;

        }

        public IEnumerable<Control> GetAllControls(Control container)
        {
            var controls = container.Controls.Cast<Control>();
            return controls.SelectMany(ctrl => GetAllControls(ctrl)).Concat(controls);
        }

        private void percentColumn()
        {
            var allTextBoxes = GetAllControls(this).OfType<TextBox>().ToList();

            foreach (TextBox txtScore in allTextBoxes.Where(t => t.Tag?.ToString() == "Score"))
            {
                string itemName = txtScore.Name.Replace("Score", "Item");
                string percentName = txtScore.Name.Replace("Score", "Percent");

                TextBox txtItem = allTextBoxes.FirstOrDefault(t => t.Name == itemName);
                TextBox txtPercent = allTextBoxes.FirstOrDefault(t => t.Name == percentName);

                if (txtItem != null && txtPercent != null)
                {
                    if (double.TryParse(txtScore.Text, out double s) &&
                        double.TryParse(txtItem.Text, out double i) && i > 0)
                    {
                        double result = ((s / i) * 60) + 40;
                        txtPercent.Text = result.ToString("F2");
                    }
                    else
                    {
                        txtPercent.Clear();
                    }
                }
            }
        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (ValidateAllGrades())
            {
                percentColumn();

                double PClassPerf = (GetPct("txtPAss") + GetPct("txtPSeat") + GetPct("txtPRecite")) / 3.0;
                txtPClassTotalPercent.Text = PClassPerf.ToString("F2");
                txtPClassPerformance.Text = PClassPerf.ToString("F2");
                double PLabEx = GetPct("txtPLab");
                txtPLabTotalPercent.Text = PLabEx.ToString("F2");
                txtPLabExercise.Text = PLabEx.ToString("F2");
                double PQuizzes = GetPct("txtPQuiz");
                txtPQuizTotalPercent.Text = PQuizzes.ToString("F2");
                txtPQuizzes.Text = PQuizzes.ToString("F2");
                double PLabExam = GetPct("txtPLExam");
                txtPLExamTotalPercent.Text = PLabExam.ToString("F2");
                txtPLabExam.Text = PLabExam.ToString("F2");
                double PWritten = GetPct("txtPWExam");
                txtPWExamTotalPercent.Text = PWritten.ToString("F2");
                txtPWrittenExam.Text = PWritten.ToString("F2");
                double prelimTotal = (PClassPerf * 0.10) + (PLabEx * 0.10) + (PQuizzes * 0.20) + (PLabExam * 0.20) + (PWritten * 0.40);
                txtPGrade.Text = prelimTotal.ToString("F2");

                double MClassPerf = (GetPct("txtMAss") + GetPct("txtMSeat") + GetPct("txtMRecite")) / 3.0;
                txtMClassTotalPercent.Text = MClassPerf.ToString("F2");
                txtMClassPerformance.Text = MClassPerf.ToString("F2");
                double MLabEx = GetPct("txtMLab");
                txtMLabTotalPercent.Text = MLabEx.ToString("F2");
                txtMLabExercise.Text = MLabEx.ToString("F2");
                double MQuizzes = GetPct("txtMQuiz");
                txtMQuizTotalPercent.Text = MQuizzes.ToString("F2");
                txtMQuizzes.Text = MQuizzes.ToString("F2");
                double MLabExam = GetPct("txtMLExam");
                txtMLExamTotalPercent.Text = MLabExam.ToString("F2");
                txtMLabExam.Text = MLabExam.ToString("F2");
                double MWritten = GetPct("txtMWExam");
                txtMWExamTotalPercent.Text = MWritten.ToString("F2");
                txtMWrittenExam.Text = MWritten.ToString("F2");
                double midtermTotal = (MClassPerf * 0.10) + (MLabEx * 0.10) + (MQuizzes * 0.20) + (MLabExam * 0.20) + (MWritten * 0.40);
                txtMGrade.Text = midtermTotal.ToString("F2");

                double FClassPerf = (GetPct("txtFAss") + GetPct("txtFSeat") + GetPct("txtFRecite")) / 3.0;
                txtFClassTotalPercent.Text = FClassPerf.ToString("F2");
                txtFClassPerformance.Text = FClassPerf.ToString("F2");
                double FLabEx = GetPct("txtFLab");
                txtFLabTotalPercent.Text = FLabEx.ToString("F2");
                txtFLabExercise.Text = FLabEx.ToString("F2");
                double FQuizzes = GetPct("txtFQuiz");
                txtFQuizTotalPercent.Text = FQuizzes.ToString("F2");
                txtFQuizzes.Text = FQuizzes.ToString("F2");
                double FProject = (GetPct("txtFPresent") + GetPct("txtFManuscript")) / 2.0;
                txtFProjectTotalPercent.Text = FProject.ToString("F2");
                txtFFinalProject.Text = FProject.ToString("F2");
                double FWritten = GetPct("txtFWExam");
                txtFWExamTotalPercent.Text = FWritten.ToString("F2");
                txtFWrittenExam.Text = FWritten.ToString("F2");
                double finalsTotal = (FClassPerf * 0.05) + (FLabEx * 0.10) + (FQuizzes * 0.20) + (FProject * 0.25) + (FWritten * 0.40);
                txtFGrade.Text = finalsTotal.ToString("F2");

                double finalGrade = (prelimTotal * 0.33) + (midtermTotal * 0.33) + (finalsTotal * 0.33);

                txtPrelimGrade.Text = prelimTotal.ToString("F2");
                txtMidtermGrade.Text = midtermTotal.ToString("F2");
                txtFinalsGrade.Text = finalsTotal.ToString("F2");
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            
        }

        private double GetPct(string prefix)
        {
            var scores = GetAllControls(this).OfType<TextBox>()
                .Where(t => t.Name.StartsWith(prefix) && t.Name.Contains("Score"))
                .ToList();

            double totalPct = 0;
            int count = 0;

            foreach (var sBox in scores)
            {
                string iName = sBox.Name.Replace("Score", "Item");
                TextBox iBox = GetAllControls(this).OfType<TextBox>().FirstOrDefault(t => t.Name == iName);

                if (double.TryParse(sBox.Text, out double s) && double.TryParse(iBox.Text, out double i) && i > 0)
                {
                    totalPct += ((s / i) * 60) + 40;
                    count++;
                }
            }
            return count > 0 ? totalPct / count : 0;
        }
        

        private void ClearControlsRecursively(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textbox)
                {
                    textbox.Clear();
                }

                if (control.HasChildren)
                {
                    ClearControlsRecursively(control);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            GroupBox[] groups = { gbPClassPerformance, gbPLabExercise, gbPQuizzes, gbPLabExam, gbPWrittenExam, gbPGrade,
                gbMClassPerformance, gbMLabExercise, gbMQuizzes, gbMLabExam, gbMWrittenExam, gbMGrade,
                gbFClassPerformance, gbFLabExercise, gbFQuizzes, gbFinalProject, gbFWrittenExam, gbFGrade,
                gbStudentInfo, gbFinalGrade};

            foreach (var group in groups)
            {
                foreach (Control control in group.Controls)
                {
                    ClearControlsRecursively(group);
                }
            }
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
