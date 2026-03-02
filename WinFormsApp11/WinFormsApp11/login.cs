using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp11
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //GET USERNAME AND PASSWORD FROM THE TEXTBOXES, REMOVE EXTRA SPACE
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //CHECH IF USERNAME OR PASSWORD IS EMPTY
            if (username == "" || password == "")
            {
                MessageBox.Show("Please Enter Username and Password.");
                return; //STOP THE LOGIN PROCESS / PROGRAM
                
            }
            //CREATE DATABASE CONNECTEN
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); // OPEN DATABASE
                //SQL QUERY TO COUNT MATCHING USERNAME AND PASSWORD
                string query = "SELECT COUNT(*) FROM users WHERE username =@username and password = @password";
                //CREAT THE SQL COMMAND AND STORE TO THE VARIAL NAME CMD

                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //ADD PARAMETERS TO PREVENT SQL INJECTION

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@Password", password);


                //EXECYTE CMD AND GET THE RESULT USING VARIABALE COUNT

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); //RELEASE COMMAND RESOURCES

                //IF CONDITON 1 RECORD FOUND, SUCESSFULL LOGIN

                if (count ==1)
                {
                    //SUCCESS LOGIN
                    MessageBox.Show("Login Succesful");
                    //OPEN DASHBOARD
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }

            }
            catch (Exception ex) 
            {
                //IF ERROR
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
