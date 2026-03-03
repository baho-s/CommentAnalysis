using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayerUI
{
    public partial class Form1 : Form
    {
        private readonly IStoreService _storeService;
        
        public Form1()
        {
            _storeService = new StoreManager(new EfStoreDal());
            InitializeComponent(); 
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

            var stores = _storeService.TGetAll();
            dataGridView1.DataSource = stores;


        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSumComment_Click(object sender, EventArgs e)
        {
            try
            {
                
                int total = _storeService.TGetStoreCommentCount(StoreId());
                lblSumComment.Text = total.ToString();
            }
            catch (Exception)
            {

                MessageBox.Show("Lütfen bir mağaza seçiniz.");
            }
            
        }

        private void btnSumRating_Click(object sender, EventArgs e)
        {
            int _sumRating = _storeService.TGetTotalRating(StoreId());
            lblSumRating.Text = _sumRating.ToString();
        }

        int StoreId()
        {
            return Convert.ToInt32(dataGridView1.CurrentRow.Cells["StoreId"].Value);
        }

        private void btnStoreRating_Click(object sender, EventArgs e)
        {
            double storeRating = _storeService.GetStoreRating(StoreId());
            lblStoreRating.Text = storeRating.ToString("0.00");
        }
    }
}
