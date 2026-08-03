using ApplicationService.DTOs;
using ApplicationService.DTOs.PersonDto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows.Forms;

namespace View
{
    public partial class PersonForm : Form
    {


        enum FormMode
        {
            Add,
            Edite
        }
        FormMode mode;

        private readonly PersonApplicationService _personApplicationService;
        public PersonForm()
        {
            InitializeComponent();
            _personApplicationService = new PersonApplicationService();
        }


        private void button1_Click(object sender, EventArgs e)
        {
           // txtFirstName.Text = null;
           // txtLastName.Text = null;
            var postpersondto = new PostPersonDto()
            {
                FName = txtFirstName.Text,
                LName = txtLastName.Text,
            };

            _personApplicationService.Insert(postpersondto);
            MessageBox.Show("saving is done");
            dgvname.DataSource = _personApplicationService.GetAllPerson();
         
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvname.DataSource = _personApplicationService.GetAllPerson();
            MessageBox.Show("fetching is done");
        }
        private void btnAdd_Load(object sender, EventArgs e)
        {
            dgvname.DataSource = _personApplicationService.GetAllPerson();
        }

        private void btnEdite_Click(object sender, EventArgs e)
        {
          
            //txtFirstName.Text = dgvname.CurrentRow.Cells[1].Value.ToString();
            //txtLastName.Text = dgvname.CurrentRow.Cells[2].Value.ToString();
            var postpersondto = new PostPersonDto()
            {
                Id = Convert.ToInt32(dgvname.CurrentRow.Cells[0].Value),
                FName = txtFirstName.Text,
                LName= txtLastName.Text,
            };
            DialogResult result = MessageBox.Show("Are you sure about your edit?", "question",

                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _personApplicationService.update(postpersondto);

                MessageBox.Show("updating is done");
            }
            else
            {

            }
            dgvname.DataSource=_personApplicationService.GetAllPerson();
        }

        private void dgvname_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            //if (mode == FormMode.Add)
            //{

            //    var Add = new PostPersonDto()
            //    {
            //        FName = txtFirstName.Text,
            //        LName = txtLastName.Text,
            //        Id = Convert.ToInt32(dgvname.CurrentRow.Cells[0].Value)
            //    };
            //    _personApplicationService.Insert(Add);
            //    MessageBox.Show("New person added successfully.");
            //}
            //else if (mode == FormMode.Edite)
            //{

            //    var dto = new PostPersonDto()
            //    {
            //        FName = txtFirstName.Text,
            //        LName = txtLastName.Text,
            //        Id = Convert.ToInt32(dgvname.CurrentRow.Cells[0].Value)
            //    };
            //    DialogResult result = MessageBox.Show("Are you sure about your edit?", "question",
            //              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    if (result == DialogResult.Yes)
            //    {
            //        _personApplicationService.update(dto);
            //        MessageBox.Show("updating is done");
            //    }
            //    else
            //    {

            //    }

            //}
            //dgvname.DataSource = _personApplicationService.GetAllPerson();
        }



        private void button3_Click(object sender, EventArgs e)
        {

            int Id = Convert.ToInt32(dgvname.CurrentRow.Cells[0].Value);

          DialogResult result=  MessageBox.Show("Are you sure you want to delete this row?"
              , "question"
                , MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(result == DialogResult.Yes)
            {
                _personApplicationService.Delete(Id);
                MessageBox.Show("Delete is done");
            }
            else { }
            
            dgvname.DataSource= _personApplicationService.GetAllPerson();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvname_Click(object sender, EventArgs e)
        {

        }

        private void dgvname_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtFirstName.Text = dgvname.CurrentRow.Cells[1].Value.ToString();
            txtLastName.Text = dgvname.CurrentRow.Cells[2].Value.ToString();
            
        }
    }
}
