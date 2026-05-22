﻿/*
 * Pizzería Campus Express - Gestión de pedidos con Queue y Stack
 * Compatible con SharpDevelop 4.4 / .NET Framework 2.0+
 */

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace laboratoriPizzeriaCampusExpress
{
    public partial class MainForm : Form
    {
        // Colecciones principales: FIFO para pedidos, LIFO para bitácora
        private Queue<string> colaPedidos = new Queue<string>();
        private Queue<string> colaPremiun = new Queue<string>();
        private Stack<string> pilaBitacora = new Stack<string>();
        

        public MainForm()
        {
            InitializeComponent();
            ActualizarUI();
        }


        // PASO 1: Nuevo pedido (FIFO entrada)
        private void BtnNuevoPedido_Click(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();


            // Validar entrada
            if (string.IsNullOrEmpty(cliente))
            {
                lblEstado.Text = "❌ El nombre del cliente no puede estar vacío.";
                return;
            }
            

            // Agregar a la cola
            colaPedidos.Enqueue(cliente);


            // Registrar en la pila
            pilaBitacora.Push(string.Format("PEDIDO: {0}", cliente));
            

            // Limpiar campo y actualizar
            txtCliente.Clear();
            lblEstado.Text = string.Format("✅ Pedido registrado para {0}", cliente);
            ActualizarUI();
        }


        // PASO 2: Entregar pedido (FIFO salida)
        private void BtnEntregar_Click(object sender, EventArgs e)
        {
            // [MODIFICACIÓN 1]: Validar que existan elementos en alguna de las dos colas
            if (colaPremiun.Count == 0 && colaPedidos.Count == 0)
            {
                lblEstado.Text = string.Format("❌ No hay pedidos pendientes.");
                return;
            }

            string cliente = "";

            // [MODIFICACIÓN 2]: Prioridad absoluta para la cola Premiun
            if (colaPremiun.Count > 0)
            {
                cliente = colaPremiun.Dequeue();
                pilaBitacora.Push(string.Format("ENTREGADO_PREMIUN: {0}", cliente));
                lblEstado.Text = string.Format("👑 Pedido Premiun entregado a {0}", cliente);
            }
            else // Si no hay pedidos VIP, se procesa la cola normal
            {
                cliente = colaPedidos.Dequeue();
                pilaBitacora.Push(string.Format("ENTREGADO: {0}", cliente));
                lblEstado.Text = string.Format("🍕 Pedido entregado a {0}", cliente);
            }

            ActualizarUI();
        }


        // PASO 3: Deshacer última acción (LIFO + lógica de reversión)
        private void BtnDeshacer_Click(object sender, EventArgs e)
        {
            if (pilaBitacora.Count == 0)
            {
                lblEstado.Text = string.Format("📭 No hay acciones para deshacer.");
                return;
            }

            string ultimaAccion = pilaBitacora.Pop();
            string nombre = "";


            if (ultimaAccion.StartsWith("PEDIDO:"))
            {
                nombre = ultimaAccion.Substring(8);
                
                Queue<string> temporal = new Queue<string>(colaPedidos);
               
                colaPedidos.Clear();
                foreach (string p in temporal)
                {
                    if (p != nombre)
                        colaPedidos.Enqueue(p);
                }
                lblEstado.Text = string.Format("↩️ Se deshizo el pedido de {0}", nombre);
            }
            else if (ultimaAccion.StartsWith("PREMIUN:"))
            {
                nombre = ultimaAccion.Substring(9);
                Queue<string> temporal = new Queue<string>(colaPremiun);

                colaPremiun.Clear();
                foreach (string p in temporal)
                {
                    if (p != nombre)
                        colaPremiun.Enqueue(p);
                }
                lblEstado.Text = string.Format(" Se deshizo el pedido Premiun de {0}", nombre);
            }
            else if (ultimaAccion.StartsWith("ENTREGADO:"))
            {
                // Extraer nombre del cliente
                nombre = ultimaAccion.Substring(11);
               
                // Volver a encolar
                colaPedidos.Enqueue(nombre);
               
                lblEstado.Text = string.Format(" Se deshizo la entrega a {0}", nombre);
            }
            else if (ultimaAccion.StartsWith("ENTREGADO_PREMIUN:"))
            {
                nombre = ultimaAccion.Substring(18);
                colaPremiun.Enqueue(nombre);

                lblEstado.Text = string.Format(" Se deshizo la entrega Premiun a {0}", nombre);
            }
            else
            {
                lblEstado.Text = string.Format(" Acción desconocida en bitácora.");
            }


            ActualizarUI();
        }


        // PASO 4: Limpiar todo (reiniciar sistema)
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            colaPedidos.Clear();
            colaPremiun.Clear();
            pilaBitacora.Clear();
            lblEstado.Text = string.Format("🧹 Sistema reiniciado.");
            ActualizarUI();
        }


        // Sincronizar la interfaz con el estado actual
        private void ActualizarUI()
        {
            // Limpiar listas visuales
            lstPedidos.Items.Clear();
            lstBitacora.Items.Clear();

            foreach (string p in colaPremiun)
                lstPedidos.Items.Add(string.Format("[ VIP] {0}", p));

            // Mostrar cola de pedidos
            foreach (string p in colaPedidos)
                lstPedidos.Items.Add(p);

     
            if (colaPedidos.Count == 0 && colaPremiun.Count == 0)
                lstPedidos.Items.Add("(Sin pedidos pendientes)");


            // Mostrar bitácora (pila)
            foreach (string accion in pilaBitacora)
                lstBitacora.Items.Add(accion);
            if (pilaBitacora.Count == 0)
                lstBitacora.Items.Add("(Sin acciones registradas)");

            lblContador.Text = string.Format("Pedidos Norm: {0} | Premiun: {1} | Bitácora: {2}",
                colaPedidos.Count, colaPremiun.Count, pilaBitacora.Count);
        }

        void PremiunClick(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();

            // Validar entrada del campo de texto
            if (string.IsNullOrEmpty(cliente))
            {
                lblEstado.Text = "❌ El nombre del cliente Premiun no puede estar vacío.";
                return;
            }

            // Registrar en la estructura especializada VIP
            colaPremiun.Enqueue(cliente);
            pilaBitacora.Push(string.Format("PREMIUN: {0}", cliente));

            // Restablecer controles de la interfaz de usuario
            txtCliente.Clear();
            lblEstado.Text = string.Format(" Pedido PREMIUN registrado para {0}", cliente);
            ActualizarUI();
        }
    }
}
