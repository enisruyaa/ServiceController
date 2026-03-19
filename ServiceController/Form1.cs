using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ServiceProcess;
namespace ServiceController
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnStop.Enabled = false;
            btnRestart.Enabled = false;
            btnClear.Enabled = false;
            timer1.Interval = 2000;
            timer1.Enabled = false;
        }

        private void ShowServiceStatus(string serviceName)
        {
            System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController(serviceName);

            dgvServices.Rows.Clear();

            sc.Refresh();

            int row = dgvServices.Rows.Add();
            dgvServices.Rows[row].Cells[0].Value = sc.ServiceName;
            dgvServices.Rows[row].Cells[1].Value = sc.Status.ToString();

            if (sc.Status == ServiceControllerStatus.Running)
            {
                dgvServices.Rows[row].Cells[1].Style.BackColor = Color.FromArgb(34, 197, 94);       // Yeşil
                dgvServices.Rows[row].Cells[1].Style.SelectionBackColor = Color.FromArgb(34, 197, 94);
                dgvServices.Rows[row].Cells[1].Style.ForeColor = Color.White;
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                btnRestart.Enabled = true;
            }
            else if (sc.Status == ServiceControllerStatus.Stopped)
            {
                dgvServices.Rows[row].Cells[1].Style.BackColor = Color.FromArgb(239, 68, 68);       // Kırmızı
                dgvServices.Rows[row].Cells[1].Style.SelectionBackColor = Color.FromArgb(239, 68, 68);
                dgvServices.Rows[row].Cells[1].Style.ForeColor = Color.White;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
            else
            {
                dgvServices.Rows[row].Cells[1].Style.BackColor = Color.FromArgb(245, 158, 11);       // Sarı (Pending vs)
                dgvServices.Rows[row].Cells[1].Style.SelectionBackColor = Color.FromArgb(245, 158, 11);
                dgvServices.Rows[row].Cells[1].Style.ForeColor = Color.Black;
                btnStart.Enabled = false;
                btnStop.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string serviceName = txtServiceName.Text.Trim();

            if (string.IsNullOrEmpty(serviceName))
            {
                MessageBox.Show("Please enter a service name.");
                return;
            }

            else
            {
                System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController(serviceName); 

                dgvServices.Rows.Clear();

                try
                {
                    ShowServiceStatus(serviceName);
                    btnSearch.Enabled = false; // Tekrar aramayı engellemesi adına
                    btnClear.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string serviceName = txtServiceName.Text.Trim();

            if (string.IsNullOrEmpty(serviceName))
            {
                MessageBox.Show("Please enter a service name.");
                return;
            }

            System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController(serviceName);

            try
            {
                if (sc.Status != ServiceControllerStatus.Running)
                {
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running);
                }

                ShowServiceStatus(serviceName);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Service Operation Failed : " + ex.Message);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show("Error of authorization or service protection : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General Eroor : " + ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {         
                string serviceName = txtServiceName.Text.Trim();

                if (string.IsNullOrEmpty(serviceName))
                {
                    MessageBox.Show("Please enter a service name.");
                    return;
                }

            System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController(serviceName);

            try
                {
                    if (sc.Status != ServiceControllerStatus.Stopped)
                    {
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped);
                    }

                    ShowServiceStatus(serviceName);
                }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Service Operation Failed : " + ex.Message);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show("Error of authorization or service protection : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General Eroor : " + ex.Message);
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            string serviceName = txtServiceName.Text.Trim();

            if (string.IsNullOrEmpty(serviceName))
            {
                MessageBox.Show("Please enter a service name.");
                return;
            }

            System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController(serviceName);

            try
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped);

                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running);

                ShowServiceStatus(serviceName);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Service Operation Failed : " + ex.Message);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show("Error of authorization or service protection : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General Eroor : " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            dgvServices.Rows.Clear();
            txtServiceName.Clear();

            btnSearch.Enabled = true;
            btnClear.Enabled = false;

            btnStart.Enabled = false;
            btnStop.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtServiceName.Text))
                return;

            try
            {
                ShowServiceStatus(txtServiceName.Text);
            }
            catch
            {
                timer1.Stop();
            }
        }

        private void btnStart_MouseHover(object sender, EventArgs e)
        {
            btnStart.BackColor = Color.FromArgb(22, 163, 74);
            btnStart.Size = new Size(110, 42);
        }

        private void btnStart_MouseLeave(object sender, EventArgs e)
        {
            btnStart.BackColor = Color.FromArgb(34, 197, 94);
            btnStart.Size = new Size(100, 40);
        }

        private void btnStop_MouseHover(object sender, EventArgs e)
        {
            btnStop.BackColor = Color.FromArgb(220, 38, 38);
            btnStop.Size = new Size(110, 42);
        }

        private void btnStop_MouseLeave(object sender, EventArgs e)
        {
            btnStop.BackColor = Color.FromArgb(239, 68, 68);
            btnStop.Size = new Size(100, 40);
        }

        private void btnRestart_MouseHover(object sender, EventArgs e)
        {
            btnRestart.BackColor = Color.FromArgb(217, 119, 6);
            btnRestart.Size = new Size(110, 42);
        }

        private void btnRestart_MouseLeave(object sender, EventArgs e)
        {
            btnRestart.BackColor = Color.FromArgb(245, 158, 11);
            btnRestart.Size = new Size(100, 40);
        }

        private void btnClear_MouseHover(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.FromArgb(75, 85, 99);
            btnClear.Font = new Font(btnClear.Font.FontFamily, 10);
        }

        private void btnClear_MouseLeave(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.FromArgb(107, 114, 128);
            btnClear.Font = new Font(btnClear.Font.FontFamily, 9);
        }

        private void btnSearch_MouseHover(object sender, EventArgs e)
        {
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Font = new Font(btnSearch.Font.FontFamily, 10);
        }

        private void btnSearch_MouseLeave(object sender, EventArgs e)
        {
            btnSearch.BackColor = Color.FromArgb(59, 130, 246);
            btnSearch.Font = new Font(btnSearch.Font.FontFamily, 9);
        }
    }
}
