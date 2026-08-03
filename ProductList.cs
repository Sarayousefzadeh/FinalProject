using ApplicationService.DTOs;
using ApplicationService.DTOs.PersonDto;
using ApplicationService.DTOs.ProductDto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View
{
    public partial class ProductList : Form
    {
        enum Formmode
        {
            add,
            edite
        };
        Formmode Producmode;

        private readonly ProductApplicationService _productApplicationService;
        public ProductList()
        {
            InitializeComponent();
            _productApplicationService = new ProductApplicationService();
        }

        private void ProductList_Load(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            MessageBox.Show("fetching is done");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           

            var postinsert = new PostProductDto()
            {
                Title = txtTitle.Text,
                Quantity = Convert.ToInt32(txtQuantity.Text),
                UnitPrice = Convert.ToInt32(txtUnitPrice.Text),

            };
            _productApplicationService.insert(postinsert);
            MessageBox.Show("adding is done");
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
        }

        private void btnEdite_Click(object sender, EventArgs e)
        {
            var postupdatedto = new PostProductDto
            {
                id = Convert.ToInt32(dgvProduct.CurrentRow.Cells[0].Value.ToString()),
                Title = txtTitle.Text,
                UnitPrice = Convert.ToInt32(txtUnitPrice.Text),
                Quantity = Convert.ToInt32(txtQuantity.Text)
            };

            DialogResult result = MessageBox.Show("Are you sure about your edit?", "question",

                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _productApplicationService.Update(postupdatedto);
                MessageBox.Show("updating is done");
            }
            else
            {

            }
          
            dgvProduct.DataSource= _productApplicationService.GetAllProduct();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvProduct.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show("Are shoure about delete?", "question"
                , MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                _productApplicationService.Delete(id);
                MessageBox.Show("deleting is done");
            }
            else
            {

            }
            dgvProduct.DataSource= _productApplicationService.GetAllProduct();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTitle.Text = dgvProduct.CurrentRow.Cells[1].Value.ToString();
            txtUnitPrice.Text = dgvProduct.CurrentRow.Cells[3].Value.ToString();
            txtQuantity.Text = dgvProduct.CurrentRow.Cells[2].Value.ToString();
        }
    }
}
