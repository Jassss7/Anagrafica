namespace Anagrafica
{
    public partial class Form1 : Form
    {
        private List<Persona> anagrafica = new List<Persona>();
        public Form1()
        {
            InitializeComponent();
        }
        private void AggiornaListbox(List<Persona> lista) //METODO HELPER
        {
            LstPersone.DataSource = null;
            LstPersone.DataSource = lista;  
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            anagrafica.Add(new Persona("mario", "rossi", new DateTime()));
            anagrafica.Add(new Persona("LUCHINO", "PORPA", new DateTime()));
            anagrafica.Add(new Persona("Maask", "Porin", new DateTime()));
            TXTcognome.Focus();
            
        }
        private void PulisciCampi() // METODO HELPER
        {
            TXTnome.Text = "";
            TXTcognome.Text="";
            txtRicerca.Text = "";
            dtData.Value = DateTime.Now;
            LstPersone.SelectedIndex = -1;
          
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(TXTnome.Text) || string.IsNullOrWhiteSpace(TXTcognome.Text))
            {
                MessageBox.Show("ERRORE");
                return;
            }
            DateTime dataselezionata = dtData.Value;
            anagrafica.Add(new Persona("j", "f", dataselezionata));
        }

        private void btnCancella_Click(object sender, EventArgs e)
        {
            Persona pSelezionata = LstPersone.SelectedItem as Persona;//casting as persona 
            if(pSelezionata == null)
            {
                MessageBox.Show($"Seleziona una persona da cancellare");
                return;
            }
        var conferma = MessageBox.Show($"Sei sicuro di voler Cancellare{pSelezionata}?", "Conferma Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if(conferma == DialogResult.Yes)
            {
                anagrafica.Remove(pSelezionata);

            }
        
        
        
        }

    }
}