using System;
using System.Drawing;
using System.Windows.Forms;

namespace ipg201_ch_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            cmbShape.SelectedIndex = 1;
            cmbColor.SelectedIndex = 0;
            cmbLocation.SelectedIndex = 0;
            cmbFill.SelectedIndex = 0;
            cmbThickness.SelectedIndex = 1;
        }

        private void Combo_Changed(object sender, EventArgs e)
        {
            bool isLineOrOutline = (cmbShape.SelectedIndex == 0 || cmbFill.SelectedIndex == 0);
            cmbThickness.Enabled = isLineOrOutline;

            drawPanel.Invalidate();
        }

        private void drawPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;


            Color selectedColor = Color.Red;
            switch (cmbColor.SelectedIndex)
            {
                case 0:
                    selectedColor = Color.Red;
                    break;
                case 1:
                    selectedColor = Color.Blue;
                    break;
                case 2:
                    selectedColor = Color.Green;
                    break;
                case 3:
                    selectedColor = Color.Orange;
                    break;
                case 4:
                    selectedColor = Color.Purple;
                    break;
            }

            int x = 30, y = 30;
            switch (cmbLocation.SelectedIndex)
            {
                case 0:
                    x = 30; y = 30;  // أعلى اليسار
                    break;
                case 1:
                    x = 220; y = 30;   // أعلى اليمين
                    break;
                case 2:
                    x = 125; y = 100; // المنتصف
                    break;
                case 3:
                    x = 125; y = 170;   // الأسفل
                    break;
            }

            // 3. تحديد سماكة الخط
            float thickness = 2;
            if (cmbThickness.SelectedItem != null)
            {
                thickness = float.Parse(cmbThickness.SelectedItem.ToString());
            }

            // إنشاء القلم للرسم العادي والفرشاة للرسم المصمت
            Pen pen = new Pen(selectedColor, thickness);

            SolidBrush brush = new SolidBrush(selectedColor);

            bool isFilled = (cmbFill.SelectedIndex == 1);

            switch (cmbShape.SelectedIndex)
            {
                case 0: // خط مستقيم (Line) - دائماً يُرسم بقلم
                    g.DrawLine(pen, x, y, x + 150, y + 60);
                    break;

                case 1: // مستطيل (Rectangle)
                    if (isFilled)
                    {
                        g.FillRectangle(brush, x, y, 150, 90);
                    }
                    else
                    {
                        g.DrawRectangle(pen, x, y, 150, 90);
                    }
                    break;

                case 2: // شكل بيضوي (Ellipse)
                    if (isFilled)
                    {
                        g.FillEllipse(brush, x, y, 150, 90);
                    }
                    else
                    {
                        g.DrawEllipse(pen, x, y, 150, 90);
                    }
                    break;

                case 3: // دائرة (Circle - العرض يساوي الارتفاع)
                    if (isFilled)
                    {
                        g.FillEllipse(brush, x, y, 100, 100);
                    }
                    else
                    {
                        g.DrawEllipse(pen, x, y, 100, 100);
                    }
                    break;
            }

            //Rectangle rect = new Rectangle(50, 50, 160, 90); // المستطيل الحاوي
            //g.DrawRectangle(Pens.Gray, rect);              // إظهار حدود المستطيل (اختياري)
            //g.DrawEllipse(Pens.Blue, rect);                // الشكل البيضوي يمس أضلاع المستطيل من الداخل

            //Rectangle rect = new Rectangle(50, 50, 160, 90);
            //rect.Location = new Point(240, 50);              
            //g.FillRectangle(Brushes.Blue, rect);
            //g.FillEllipse(Brushes.Red, rect);          
        }
    }
}
