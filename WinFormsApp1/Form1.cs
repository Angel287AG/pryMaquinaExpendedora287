using pryMaquinaExpendedora;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private List<Producto> snacks = new List<Producto>();
        public Form1()
        {
            InitializeComponent();
            snacks.Add(new Producto("agua", 20.0f, 10));
            snacks.Add(new Producto("gancito", 18.5f, 10));
            snacks.Add(new Producto("chocolate", 35.0f, 10));
            snacks.Add(new Producto("coca cola", 29.0f, 10));
            cmbProductos.DataSource = snacks;
            cmbProductos.DisplayMember = "nombre";
            ActualizaDatos();
        
        }

        private void ActualizaDatos()
        {

            Producto p = cmbProductos.SelectedItem as Producto;
            lblPrecio.Text = $"Precio: ${p.precio}";
            lblStock.Text = $"Stock: {p.inventario}";
      
            LlenarListViewProductos();
        }

        private void LlenarListViewProductos()
        {
           
            listView1.View = View.Details;

         
            listView1.Clear();
            listView1.Items.Clear();

            listView1.Columns.Add("Nombre del Producto", 150);
            listView1.Columns.Add("Precio Unitario", 100);
            listView1.Columns.Add("Inventario", 100);

        
            foreach (Producto p in snacks)
            {
   
                ListViewItem fila = new ListViewItem(p.nombre);

             
                fila.SubItems.Add($"${p.precio}");
                fila.SubItems.Add(p.inventario.ToString());

             
                listView1.Items.Add(fila);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizaDatos();
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            Producto p = (Producto)cmbProductos.SelectedItem;
            int cantidad = (int)nudCantidad.Value;
            decimal tota;
            if (p.inventario >= cantidad)
            {
                p.ProcesarCompra(cantidad);
                MessageBox.Show("producto vendido");
                ActualizaDatos();
            }
            else
            {
                MessageBox.Show("stock insuficiente");
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            Producto p = (Producto)cmbProductos.SelectedItem;
            int cantidad = (int)nudCantidad.Value;
            p.Surtirproducto(cantidad);
            ActualizaDatos();
            MessageBox.Show("producto abastecido");
        }
    }
}
