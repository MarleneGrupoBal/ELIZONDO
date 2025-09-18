using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Elizondo.DAL;

namespace Consola
{
    public partial class frmConsola : GForm
    {
        public frmConsola()
        {
            InitializeComponent();
            this.Resize += frmConsola_Resize;
            //trvCategorias.DrawMode = TreeViewDrawMode.OwnerDrawText;
            //trvCategorias.DrawNode += Tree_DrawNode;
        }

        private void Consola_Load(object sender, EventArgs e)
        {
            try
            {
                //LlenarTreeViewCategorias(trvCategorias);
                //LlenarTreeViewCategoriasConHijos();
                LlenarTreeViewCategoriasConNietos();
                //EstilizarTreeView(trvCategorias);
                ExpandirUnNivel(trvCategorias);
                lblDetalles.Left = dtvDetalle.Left + (dtvDetalle.Width - lblDetalles.Width) / 2;

                #region "Redimensionar iconos"
                //Ajustamos los iconos de los botones
                Image redimensionada1 = Globals.RedimensionarImagen(Properties.Resources.expand_lines_icon, this.btnExpandir.Width, btnExpandir.Height);
                this.btnExpandir.Image = redimensionada1;
                this.btnExpandir.ImageAlign = ContentAlignment.MiddleCenter;

                Image redimensionada2 = Globals.RedimensionarImagen(Properties.Resources.arrow_collapse_vertical_icon, this.btnColapsar.Width, btnColapsar.Height);
                this.btnColapsar.Image = redimensionada2;
                this.btnColapsar.ImageAlign = ContentAlignment.MiddleCenter;

                int ancho = 18;
                int alto = 18;

                Image redimensionada3 = Globals.RedimensionarImagen(Properties.Resources.Button_Add_icon, ancho, alto);
                this.btnAgregar.Image = redimensionada3;

                // Alinear la imagen a la derecha
                btnAgregar.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnAgregar.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnAgregar.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada4 = Globals.RedimensionarImagen(Properties.Resources.Button_edit_icon, ancho, alto);
                this.btnModificar.Image = redimensionada4;

                // Alinear la imagen a la derecha
                this.btnModificar.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnModificar.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnModificar.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada5 = Globals.RedimensionarImagen(Properties.Resources.Button_Delete_icon, ancho, alto);
                this.btnEliminar.Image = redimensionada5;

                // Alinear la imagen a la derecha
                this.btnEliminar.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnEliminar.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnEliminar.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada6 = Globals.RedimensionarImagen(Properties.Resources.Button_Close_icon, ancho, alto);
                this.btnSalir.Image = redimensionada6;

                // Alinear la imagen a la derecha
                this.btnEliminar.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnSalir.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnSalir.TextImageRelation = TextImageRelation.TextBeforeImage;
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando categorías: " + ex.Message,"Categorías",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void ExpandirUnNivel(TreeView treeView)
        {
            foreach (TreeNode nodoRaiz in treeView.Nodes)
            {
                nodoRaiz.Expand(); // Expande solo el nodo raíz
            }
        }

        private void EstilizarTreeView(TreeView tree)
        {
            #region "Formato de TreeView"
            trvCategorias.ShowNodeToolTips = true;
            trvCategorias.Scrollable = true;
            trvCategorias.DrawMode = TreeViewDrawMode.Normal;

            // Asignar ToolTips a nodos y subnodos
            foreach (TreeNode node in trvCategorias.Nodes)
            {
                node.ToolTipText = node.Text;
                foreach (TreeNode child in node.Nodes)
                {
                    child.ToolTipText = child.Text;
                }
            }

            // Calcular el ancho necesario para que los nodos no se corten
            int maxWidth = 0;
            using (Graphics g = trvCategorias.CreateGraphics())
            {
                foreach (TreeNode node in trvCategorias.Nodes)
                {
                    int width = (int)g.MeasureString(node.Text, trvCategorias.Font).Width;
                    if (width > maxWidth)
                        maxWidth = width;

                    foreach (TreeNode child in node.Nodes)
                    {
                        width = (int)g.MeasureString(child.Text, trvCategorias.Font).Width + 20; // sangría
                        if (width > maxWidth)
                            maxWidth = width;
                    }
                }
            }

            // Establecer el nuevo ancho del TreeView
            trvCategorias.Width = maxWidth + 40; // margen adicional
            #endregion
        }

        private void Tree_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            TreeView tree = sender as TreeView;

            // Define estilo por nivel
            Font fuente;
            Brush fondo;
            Brush texto;

            switch (e.Node.Level)
            {
                case 0: // Abuelos (Área)
                    fuente = new Font("Segoe UI", 14, FontStyle.Bold);
                    fondo = Brushes.LightBlue;
                    texto = Brushes.DarkBlue;
                    break;
                case 1: // Padres (Categoría)
                    fuente = new Font("Segoe UI", 12, FontStyle.Regular);
                    fondo = Brushes.LightGray;
                    texto = Brushes.Black;
                    break;
                default: // Hijos
                    fuente = new Font("Segoe UI", 10, FontStyle.Italic);
                    fondo = Brushes.White;
                    texto = Brushes.DarkGreen;
                    break;
            }

            // Dibuja el fondo
            e.Graphics.FillRectangle(fondo, e.Bounds);

            // Dibuja el texto
            TextRenderer.DrawText(e.Graphics, e.Node.Text, fuente, e.Bounds, Color.Black, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            // Evita que el TreeView dibuje el nodo por defecto
            e.DrawDefault = false;
        }

        private void LlenarTreeViewCategoriasConHijos()
        {
            this.trvCategorias.Nodes.Clear();

            using (SqlConnection conn = Elizondo.DAL.ConexionSQL.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerCategoriasConHijos", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                // Cargar resultados en múltiples tablas
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                // Tabla 0: Categorías (padres)
                // Tabla 1: Hijos unificados
                DataTable dtCategorias = ds.Tables[0];
                DataTable dtHijos = ds.Tables[1];

                foreach (DataRow cat in dtCategorias.Rows)
                {
                    TreeNode nodoPadre = new TreeNode(cat["nombre"].ToString());
                    nodoPadre.Tag = cat["id_categoria"];

                    int idCategoria = Convert.ToInt32(cat["id_categoria"]);
                    DataRow[] hijos = dtHijos.Select("id_padre = " + idCategoria);

                    foreach (DataRow hijo in hijos)
                    {
                        TreeNode nodoHijo = new TreeNode(hijo["nombre"].ToString());
                        nodoHijo.Tag = hijo["id_hijo"];
                        nodoPadre.Nodes.Add(nodoHijo);
                    }

                    this.trvCategorias.Nodes.Add(nodoPadre);
                }

                conn.Close();
            }
        }

        private void LlenarTreeViewCategoriasConNietos()
        {
            this.trvCategorias.Nodes.Clear();

            using (SqlConnection conn = Elizondo.DAL.ConexionSQL.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerCategoriasPadresHijosNietos", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                // Tablas del SP
                DataTable dtAreas = ds.Tables[0];       // Abuelos
                DataTable dtCategorias = ds.Tables[1];  // Padres
                DataTable dtHijos = ds.Tables[2];       // Nietos

                foreach (DataRow area in dtAreas.Rows)
                {
                    TreeNode nodoAbuelo = new TreeNode("🧭 AREA: " + area["nombre_area"].ToString());
                    nodoAbuelo.Tag = area["id_area"];
                    nodoAbuelo.ForeColor = Color.DarkBlue;
                    nodoAbuelo.ExpandAll();

                    int idArea = Convert.ToInt32(area["id_area"]);
                    DataRow[] categorias = dtCategorias.Select("id_area = " + idArea);

                    foreach (DataRow categoria in categorias)
                    {
                        TreeNode nodoPadre = new TreeNode("📁 " + categoria["nombre_categoria"].ToString());
                        nodoPadre.Tag = categoria["id_categoria"];
                        nodoPadre.ForeColor = Color.DarkGreen;

                        int idCategoria = Convert.ToInt32(categoria["id_categoria"]);
                        DataRow[] nietos = dtHijos.Select("id_padre = " + idCategoria);

                        foreach (DataRow nieto in nietos)
                        {
                            TreeNode nodoNieto = new TreeNode("🔸 " + nieto["nombre"].ToString());
                            nodoNieto.Tag = nieto["id_hijo"];
                            nodoNieto.ForeColor = Color.Black;
                            nodoPadre.Nodes.Add(nodoNieto);
                        }

                        nodoAbuelo.Nodes.Add(nodoPadre);
                    }

                    this.trvCategorias.Nodes.Add(nodoAbuelo);
                }

                conn.Close();
            }

            //trvCategorias.CollapseAll(); 
        }

        private void LlenarTreeViewCategorias(TreeView treeView)
        {
            DataTable dt = ObtenerCategoriasDesdeSP();

            treeView.Nodes.Clear();

            foreach (DataRow row in dt.Rows)
            {
                string nombre = row["nombre"].ToString();
                int id = Convert.ToInt32(row["id_categoria"]);

                TreeNode nodo = new TreeNode(nombre);
                nodo.Tag = id; // Guarda el ID en Tag por si lo necesitas luego
                treeView.Nodes.Add(nodo);
            }

            treeView.ExpandAll();
        }

        private DataTable ObtenerCategoriasDesdeSP()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = Elizondo.DAL.ConexionSQL.ObtenerConexion())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_ObtenerCategoriasConHijos", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (this.dtvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string categoria = trvCategorias.SelectedNode.Tag.ToString();
            int id = ObtenerIdSeleccionado(); // función que crearemos

            switch (categoria)
            {
                case "1":
                    frmABCProductos frm1 = new frmABCProductos(Accion.Modificar, id);
                    frm1.ShowDialog();

                    if (frm1.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "2":
                    int idMotor = ObtenerMotorSeleccionado();
                    frmABCMicroingredientes frm2 = new frmABCMicroingredientes(id, idMotor);
                    frm2.ShowDialog();

                    if (frm2.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "3": // "ITEMs"
                    frmABCItems frm3 = new frmABCItems(Accion.Modificar, id);
                    frm3.ShowDialog();

                    if (frm3.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "4": // "ACMs"
                    string nombre = ObtenerNombreACMRegistroSeleccionado();
                    string codigo = ObtenerCodigoACMRegistroSeleccionado();
                    string descripcion = ObtenerDescripcionAMCRegistroSeleccionado();

                    frmABCACMs frm4 = new frmABCACMs(id, nombre, codigo, descripcion);
                    frm4.ShowDialog();

                    if (frm4.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "5": // "Empaques"
                    frmABCEmpaques frm5 = new frmABCEmpaques(id);
                    frm5.ShowDialog();

                    if (frm5.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "6": // "Subproductos"
                    string codigoSub = ObtenerCodigoSubRegistroSeleccionado();
                    string descripcionSub = ObtenerDescripcionSubRegistroSubSeleccionado();

                    frmABCSubproductos frm6 = new frmABCSubproductos(id, codigoSub, descripcionSub);
                    frm6.ShowDialog();

                    if (frm6.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case "7": // "EmpaquesSubproductos"
                    string sku = ObtenerSKUSeleccionado();
                    string descripcionSubproducto = ObtenerDescripcionSubproductoSeleccionado();
                    int id_subproducto = ObtenerIdSubproductoSeleccionado();

                    frmABCEmpaquesSubproductos frm7 = new frmABCEmpaquesSubproductos(id, sku, descripcionSubproducto, id_subproducto);
                    frm7.ShowDialog();

                    if (frm7.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                default:
                    MessageBox.Show("Categoría no reconocida.","Categoría",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    break;
            }
        }

        private int ObtenerIdSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvDetalle.CurrentRow == null)
                return 0;

            object valor = dtvDetalle.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private string ObtenerSKUSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[3].Value;
            return valor != null ? valor.ToString() : "";
        }

        private string ObtenerDescripcionSubproductoSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[4].Value;
            return valor != null ? valor.ToString() : "";
        }

        private int ObtenerIdSubproductoSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvDetalle.CurrentRow == null)
                return 0;

            object valor = dtvDetalle.CurrentRow.Cells[6].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private string ObtenerNombreACMRegistroSeleccionado()
        {
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[2].Value;
            return valor != null ? valor.ToString() : "";
        }

        private string ObtenerCodigoACMRegistroSeleccionado()
        {
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[3].Value;
            return valor != null ? valor.ToString() : "";
        }

        private string ObtenerDescripcionAMCRegistroSeleccionado()
        {
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[4].Value;
            return valor != null ? valor.ToString() : "";
        }

        private string ObtenerCodigoSubRegistroSeleccionado()
        {
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[2].Value;
            return valor != null ? valor.ToString() : "";
        }

        private string ObtenerDescripcionSubRegistroSubSeleccionado()
        {
            if (this.dtvDetalle.CurrentRow == null)
                return "";

            object valor = dtvDetalle.CurrentRow.Cells[3].Value;
            return valor != null ? valor.ToString() : "";
        }

        private int ObtenerMotorSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvDetalle.CurrentRow == null)
                return 0;

            object valor = dtvDetalle.CurrentRow.Cells[2].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private void btnColapsar_Click(object sender, EventArgs e)
        {
            trvCategorias.CollapseAll();
        }

        private void btnExpandir_Click(object sender, EventArgs e)
        {
            trvCategorias.ExpandAll();
        }

        private void trvCategorias_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode nodoSeleccionado = e.Node;

            // Si es ABUELO (nivel 0), no hace nada
            if (nodoSeleccionado.Level == 0)
                return;

            TreeNode nodoPadre;

            // Si es PADRE (nivel 1), usamos el nodo seleccionado
            if (nodoSeleccionado.Level == 1)
            {
                nodoPadre = nodoSeleccionado;
            }
            else
            {
                // Si es HIJO (nivel 2), usamos su padre
                nodoPadre = nodoSeleccionado.Parent;
                trvCategorias.SelectedNode = nodoPadre; // Opcional: cambia visualmente al padre
            }

            // Obtener id_categoria desde el .Tag del nodo padre
            Globals.id_categoria = Convert.ToInt32(nodoPadre.Tag);

            CargaGrid();
        }

        private void CargaGrid()
        {
            dtvDetalle.DataSource = null;
            DataTable dt = Elizondo.DAL.ConexionSQL.ObtenerDetalle(Globals.id_categoria);
            dtvDetalle.DataSource = dt;
            dtvDetalle.AllowUserToAddRows = false;

            // Aplicar lógica según el id_categoria
            switch (Globals.id_categoria)
            {
                case 1: // PRODUCTO
                    lblDetalles.Text = "PRODUCTOS";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Width = 100;
                    dtvDetalle.Columns[3].Width = 350;
                    dtvDetalle.Columns[4].Width = 140;
                    dtvDetalle.Columns[5].Width = 330;
                    break;

                case 2: // MICROINGREDIENTE
                    lblDetalles.Text = "MICROINGREDIENTES";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Visible = false;
                    dtvDetalle.Columns[3].Width = 380;
                    dtvDetalle.Columns[4].Width = 80;
                    dtvDetalle.Columns[5].Width = 470;
                    break;

                case 3: // ITEM
                    lblDetalles.Text = "ITEMS";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Width = 100;
                    dtvDetalle.Columns[3].Width = 620;
                    dtvDetalle.Columns[4].Visible = false;
                    break;

                case 4: // ACM
                    lblDetalles.Text = "ACMs";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Width = 100;
                    dtvDetalle.Columns[3].Width = 100;
                    dtvDetalle.Columns[4].Width = 730;
                    break;

                case 5: // EMPAQUE
                    lblDetalles.Text = "EMPAQUES";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns["id_empaque"].Visible = false;
                    dtvDetalle.Columns["id_categoria"].Visible = false;
                    dtvDetalle.Columns[2].Width = 100;
                    dtvDetalle.Columns[3].Width = 50;
                    dtvDetalle.Columns[4].Width = 380;
                    dtvDetalle.Columns[5].Width = 380;
                    break;

                case 6: // SUBPRODUCTO
                    lblDetalles.Text = "SUBPRODUCTOS";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Width = 100;
                    dtvDetalle.Columns[3].Width = 830;
                    break;

                case 7: // EMPAQUE SUBPRODUCTO
                    lblDetalles.Text = "EMPAQUES SUBPRODUCTOS";
                    CentrarLabelEnDataGrid();
                    dtvDetalle.Columns[0].Visible = false;
                    dtvDetalle.Columns[1].Visible = false;
                    dtvDetalle.Columns[2].Width = 250;
                    dtvDetalle.Columns[3].Width = 250;
                    dtvDetalle.Columns[4].Width = 250;
                    dtvDetalle.Columns[5].Width = 250;
                    dtvDetalle.Columns[6].Visible = false;

                    break;
            }

            Globals.FormatearDataGridView(dtvDetalle);
        }

        private void frmConsola_Resize(object sender, EventArgs e)
        {
            CentrarLabelEnDataGrid();
        }

        private void CentrarLabelEnDataGrid()
        {
            lblDetalles.Left = dtvDetalle.Left + (dtvDetalle.Width - lblDetalles.Width) / 2;
            //lblDetalles.Top = dtvDetalle.Top + (dtvDetalle.Height - lblDetalles.Height) / 2;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            /*
             DialogResult resultado = MessageBox.Show(
                    "Esta acción cerrará la aplicación. ¿Desea continuar?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

             switch (resultado)
             {
                 case DialogResult.Yes:
                     Application.Exit();
                     break;
             }*/

             Application.Exit();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            switch (Globals.id_categoria)
            {
                case 1: // "Productos"
                    frmABCProductos frm1 = new frmABCProductos(Accion.Agregar);
                    frm1.ShowDialog();

                    if (frm1.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 2: // "Microingredientes"
                    frmABCMicroingredientes frm2 = new frmABCMicroingredientes();
                    frm2.ShowDialog();

                    if (frm2.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 3: // "ITEMs"
                    frmABCItems frm3 = new frmABCItems();
                    frm3.ShowDialog();

                    if (frm3.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 4: // "ACMs"
                    frmABCACMs frm4 = new frmABCACMs();
                    frm4.ShowDialog();

                    if (frm4.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 5: // "Empaques"
                    frmABCEmpaques frm5 = new frmABCEmpaques();
                    frm5.ShowDialog();

                    if (frm5.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 6: // "Subproductos"
                    frmABCSubproductos frm6 = new frmABCSubproductos();
                    frm6.ShowDialog();

                    if (frm6.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                case 7: // "EmpaquesSubproductos"
                    frmABCEmpaquesSubproductos frm7 = new frmABCEmpaquesSubproductos();
                    frm7.ShowDialog();

                    if (frm7.HuboCambios)
                    {
                        CargaGrid(); // Tu método para recargar el DataGridView
                    }
                    break;
                default:
                    MessageBox.Show("Selecciona una categoría válida.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    break;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.dtvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int id = ObtenerIdSeleccionado();

            switch (Globals.id_categoria)
            {
                case 1: // "Productos"
                    var resultado = MessageBox.Show("El Producto seleccionado será eliminado,  si el Producto se encuentra asignado a un Item, no podrá ser eliminado. ¿Confirma que desea eliminar el Producto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {
                        try
                        {
                            ConexionSQL.EliminaProducto(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El Producto no puede ser eliminado porque está asignado a un Item", "Eliminar Producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar Producto: " + ex.Message, "Eliminar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    break;
                case 2: // "Microingredientes"
                    var resultado2 = MessageBox.Show("El Microingrediente seleccionado será eliminado, si el Microingrediente se encuentra asignado a un Producto, no podrá ser eliminado. ¿Confirma que desea eliminar el Microingrediente?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado2 == DialogResult.Yes)
                    {
                        try
                        {
                            MicroingredienteDAL.EliminaMicroingrediente(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El Microingrediente no puede ser elminado porque está asignado a un Producto", "Eliminar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar Microingrediente: " + ex.Message, "Eliminar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    break;
                case 3: // "ITEMs"
                    var resultado3 = MessageBox.Show("El Item seleccionado será eliminado, si el Item se encuentra asignado a un Empaque, no podrá ser eliminado. ¿Confirma que desea eliminar el Item?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado3 == DialogResult.Yes)
                    {
                        try
                        {
                            ItemDAL.EliminaItem(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El Item no puede ser eliminado porque está asignado a un Empaque", "Eliminar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar Item: " + ex.Message, "Eliminar Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    break;
                case 4: // "ACMs"
                    var resultado4 = MessageBox.Show("El ACM seleccionado será eliminado, si el ACM se encuentra asignado a un Item, no podrá ser eliminado. ¿Confirma que desea eliminar el ACM?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado4 == DialogResult.Yes)
                    {
                        try
                        {
                            ACMDAL.EliminaACM(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El ACM no puede ser eliminado porque está asignado a un Item", "Eliminar ACM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar ACM: " + ex.Message, "Eliminar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    break;
                case 5: // "Empaques"
                    var resultado5 = MessageBox.Show("El Empaque seleccionado será eliminado. ¿Confirma esta acción?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado5 == DialogResult.Yes)
                    {
                        try
                        {
                            EmpaqueDAL.EliminaEmpaque(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("Error al eliminar Empaque: " + ex.Message, "Eliminar Empaque", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    break;
                case 6: // "Subproductos"
                    var resultado6 = MessageBox.Show("El Subproducto seleccionado será eliminado, si el Subproducto se encuentra asignado a un Empaque Subproducto, no podrá ser eliminado. ¿Confirma que desea eliminar el Subproducto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado6 == DialogResult.Yes)
                    {
                        try
                        {
                            Elizondo.DAL.SubproductoDAL.EliminaSubproducto(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El Subproducto no puede ser eliminado porque está asignado a un Empaque Subproducto", "Eliminar Subproducto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar Subproducto: " + ex.Message, "Eliminar Subproducto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    break;
                case 7: // "EmpaquesSubproductos"
                    var resultado7 = MessageBox.Show("El Empaque Subproducto seleccionado será eliminado. ¿Confirma esta acción?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado7 == DialogResult.Yes)
                    {
                        try
                        {
                            Elizondo.DAL.EmpaqueSubproductoDAL.EliminaEmpaqueSubproducto(id);
                            CargaGrid();
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("Error al eliminar Empaque Subproducto: " + ex.Message, "Eliminar Empaque Subproducto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    break;
                default:
                    MessageBox.Show("Selecciona una categoría válida.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    break;
            }
        }

        private void dtvDetalle_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnModificar_Click(sender, e);
            }
        }

        private void frmConsola_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
           "Esta acción cerrará la aplicación. ¿Desea continuar?",
           "Confirmación",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Question,
           MessageBoxDefaultButton.Button1);

            switch (resultado)
            {
                case DialogResult.Yes:
                    
                    break;
                case DialogResult.No:
                    e.Cancel = true;
                    break;
            }
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}