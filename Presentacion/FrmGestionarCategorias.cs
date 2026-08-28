using Dominio;
using System.ComponentModel;


namespace Presentacion
{
    public partial class FrmGestionarCategorias : Form
    {
        // Definir lista de categorias enlazada al DataGridView
        private BindingList<Categoria> _ListaCategoria = new BindingList<Categoria>();


        public FrmGestionarCategorias()
        {
            InitializeComponent();
        }

        private void btnProbarCategoria_Click(object sender, EventArgs e)
        {
            Categoria oCategoria1 = new Categoria();
            oCategoria1.Id = 1;
            oCategoria1.Nombre = "Electrónica";
            oCategoria1.Descripcion = "Dispositivos electrónicos";
            oCategoria1.Activa = true;
            // Mostrar los valores de las propiedades en un MessageBox
            MessageBox.Show($"Id: {oCategoria1.Id}\nNombre: {oCategoria1.Nombre}\nDescripción: {oCategoria1.Descripcion}\nActiva: {oCategoria1.Activa}");
            // Crear otra instancia de Categoria y asignar valores a las propiedades
            Categoria oCategoria2 = new Categoria();
            oCategoria2.Id = 2;
            oCategoria2.Nombre = "Ropa";
            oCategoria2.Descripcion = "Artículos de vestir";
            oCategoria2.Activa = false;
            // Mostrar los valores de las propiedades en un MessageBox
            MessageBox.Show($"Id: {oCategoria2.Id}\nNombre: {oCategoria2.Nombre}\nDescripción: {oCategoria2.Descripcion}\nActiva: {oCategoria2.Activa}");
            //Agregar las instancias de Categoria a la lista de categorias
            _ListaCategoria.Add(oCategoria1);
            _ListaCategoria.Add(oCategoria2);
        }

        private void FrmGestionarCategorias_Load(object sender, EventArgs e)
        {
            // Enlazar la lista de categorias al DataGridView
            dgvListaCategoria.DataSource = _ListaCategoria;

        }

        private void btnCrearCategoria_Click(object sender, EventArgs e)
        {
            //Calcular los valores por el usuario en los TextBox
            string nombre = txtNombre.Text;
            string descripcion = txtDescripcion.Text;
            // Crear una nueva instancia de Categoria 
            Categoria nuevaCategoria = new Categoria
            {
                Id = _ListaCategoria.Count + 1, // Asignar un Id incremental
                Nombre = nombre,
                Descripcion = descripcion,
                Activa = true // Por defecto, la nueva categoría está activa
            };
            // Agregar la nueva categoría a la lista
            _ListaCategoria.Add(nuevaCategoria);
            //4 Limpiar los TextBox después de agregar la categoría
            LimpiarControles();

        }

        private void LimpiarControles()
        {
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControles();

        }
    }
}


