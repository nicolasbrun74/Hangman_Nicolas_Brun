using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;


namespace hangman_Nicolas_Brun
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        //<!--**************************************** Zone variables *****************************************************-->

        private Random random = new Random(); //Permet de générer un nombre au hasard.
        MediaPlayer playMedia = new MediaPlayer();

        private DispatcherTimer timer;
        private int tempsRestant = 60; //Stocke le temps restant sous forme de nombre entier.

        // Mot à deviner
        private string motADeviner;

        // AJOUT : Mot affiché avec des tirets
        private string motCache;

        private bool partieTerminee = false;


        // Nombre d'erreurs autorisées
        private int erreurs = 0;

        // Nombre maximum d'erreurs
        private int erreursMax = 6;

        // Lettres déjà utilisées
        private string lettresUtilisees = "";

        // Tableau des thèmes et des mots
        private List<string> mots = new List<string>(); // Liste qui stocke tous les mots récupérés dans le fichier texte.


        //<!--**************************************** Fin Zone variables *****************************************************-->


        //<!--**************************************** Zone constructeur *****************************************************-->

        public MainWindow()
        {
            InitializeComponent();

            ChargerMots();

            var uri = new Uri(@"Musique/Jungle_music.mp3", UriKind.Relative); //Permet de définir le chemin d'accès au fichier audio.

            playMedia.Open(uri);
            playMedia.Play();

            // Initialisation du chronomètre
            timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1); //Permet de définir une durée
            timer.Tick += new EventHandler(timer_tick); //Associe un événement à une méthode qui sera exécutée.

            NouveauMot();
        }

        //<!--**************************************** Fin Zone constructeur *****************************************************-->

        //<!--**************************************** Zone Chargement des mots *****************************************************-->

        private void ChargerMots()
        {
            using (var MyFile = File.OpenText(@"Ressource/mot_pendu.txt"))
            {
                string TxtContent = null;

                do
                {
                    TxtContent = MyFile.ReadLine();

                    if (TxtContent != null && TxtContent != "")
                    {
                        mots.Add(TxtContent);
                    }

                } while (TxtContent != null);
            }
        }

        //<!--**************************************** Fin Zone Chargement des mots *****************************************************-->

        //<!--**************************************** Zone Chronomètre *****************************************************-->

        private void timer_tick(object sender, EventArgs e)
        {
            tempsRestant--;

            txtTimer.Text = "Temps : " + tempsRestant + " s";

            if (tempsRestant <= 0)
            {
                timer.Stop();
                partieTerminee = true;

                MessageBox.Show("Temps écoulé ! Tu as perdu !");
            }
        }

        //<!--**************************************** Fin Zone Chronomètre *****************************************************-->


        //<!--**************************************** Zone Nouveau mot *****************************************************-->

        private void NouveauMot()
{
            // Choisir un nouveau mot au hasard
            int index = random.Next(mots.Count); 
            motADeviner = mots[index];

    // Cacher les lettres
    motCache = "";

    for (int i = 0; i < motADeviner.Length; i++)
    {
        motCache = motCache + "_ "; //Ajoute un tiret pour cacher chaque lettre du mot.
            }

    // Réinitialiser les erreurs
    erreurs = 0;

    // Réinitialiser les lettres utilisées
    lettresUtilisees = "";

    // Réinitialiser la partie
    partieTerminee = false;

    // Réinitialiser les boutons
    ReinitialiserBoutons();

    // Afficher le mot caché
    txtMot.Text = motCache;

    // Afficher le pendu
    AfficherPendu();

            tempsRestant = 60;
            txtTimer.Text = "Temps : " + tempsRestant + " s";

            timer.Stop();
            timer.Start();
        }

        //<!--**************************************** Fin Zone Nouveau mot *****************************************************-->

        //<!--**************************************** Zone Réinitialisation des boutons *****************************************************-->

        private void ReinitialiserBoutons() //Supprime la couleur personnalisée du bouton pour rétablir sa valeur par défaut.
        {
            bouton_a.IsEnabled = true; //Le bouton « A » redevient utilisable.
            bouton_b.IsEnabled = true;
            bouton_c.IsEnabled = true;
            bouton_d.IsEnabled = true;
            bouton_e.IsEnabled = true;
            bouton_f.IsEnabled = true;
            bouton_g.IsEnabled = true;
            bouton_h.IsEnabled = true;
            bouton_i.IsEnabled = true;
            bouton_j.IsEnabled = true;
            bouton_k.IsEnabled = true;
            bouton_l.IsEnabled = true;
            bouton_m.IsEnabled = true;
            bouton_n.IsEnabled = true;
            bouton_o.IsEnabled = true;
            bouton_p.IsEnabled = true;
            bouton_q.IsEnabled = true;
            bouton_r.IsEnabled = true;
            bouton_s.IsEnabled = true;
            bouton_t.IsEnabled = true;
            bouton_u.IsEnabled = true;
            bouton_v.IsEnabled = true;
            bouton_w.IsEnabled = true;
            bouton_x.IsEnabled = true;
            bouton_y.IsEnabled = true;
            bouton_z.IsEnabled = true;

            bouton_a.ClearValue(Button.BackgroundProperty); //Supprimes la couleur personnalisée du bouton A.
            bouton_b.ClearValue(Button.BackgroundProperty);
            bouton_c.ClearValue(Button.BackgroundProperty);
            bouton_d.ClearValue(Button.BackgroundProperty);
            bouton_e.ClearValue(Button.BackgroundProperty);
            bouton_f.ClearValue(Button.BackgroundProperty);
            bouton_g.ClearValue(Button.BackgroundProperty);
            bouton_h.ClearValue(Button.BackgroundProperty);
            bouton_i.ClearValue(Button.BackgroundProperty);
            bouton_j.ClearValue(Button.BackgroundProperty);
            bouton_k.ClearValue(Button.BackgroundProperty);
            bouton_l.ClearValue(Button.BackgroundProperty);
            bouton_m.ClearValue(Button.BackgroundProperty);
            bouton_n.ClearValue(Button.BackgroundProperty);
            bouton_o.ClearValue(Button.BackgroundProperty);
            bouton_p.ClearValue(Button.BackgroundProperty);
            bouton_q.ClearValue(Button.BackgroundProperty);
            bouton_r.ClearValue(Button.BackgroundProperty);
            bouton_s.ClearValue(Button.BackgroundProperty);
            bouton_t.ClearValue(Button.BackgroundProperty);
            bouton_u.ClearValue(Button.BackgroundProperty);
            bouton_v.ClearValue(Button.BackgroundProperty);
            bouton_w.ClearValue(Button.BackgroundProperty);
            bouton_x.ClearValue(Button.BackgroundProperty);
            bouton_y.ClearValue(Button.BackgroundProperty);
            bouton_z.ClearValue(Button.BackgroundProperty);
        }

        //<!--**************************************** Fin Zone Réinitialisation des boutons *****************************************************-->

        //<!--**************************************** Zone Vérification de la lettre *****************************************************-->

        private void VerifierLettre(char lettre, Button bouton)
        {
            if (partieTerminee)
            {
                return;
            }

            if (lettresUtilisees.Contains(lettre))
            {
                return;
            }

            lettresUtilisees = lettresUtilisees + lettre;

            // Désactiver le bouton
            bouton.IsEnabled = false;

            if (motADeviner.Contains(lettre))
            {

                char[] caracteres = motADeviner.ToCharArray();

                for (int i = 0; i < motADeviner.Length; i++)
                {
                    if (motADeviner[i] == lettre)
                    {
                        caracteres[i] = lettre;
                    }
                    else
                    {
                        caracteres[i] = motCache[i * 2];
                    }
                }

                motCache = "";

                for (int i = 0; i < caracteres.Length; i++)
                {
                    motCache = motCache + caracteres[i] + " "; //Ajoute un espace après chaque caractère affiché.
                }

                txtMot.Text = motCache;

                if (!motCache.Contains('_')) //Vérifie qu'il ne reste plus de tiret dans le mot.
                {
                    partieTerminee = true;
                    timer.Stop(); // Arrête le chronomètre.
                    MessageBox.Show("Bravo ! Tu as gagné !"); //Affiche une fenêtre avec un message à l'utilisateur.
                }
            }
            else
            {

                erreurs++; //Ajoute une erreur au compteur.

                AfficherPendu(); //Actualise l'image du pendu.

                if (erreurs >= erreursMax) //Vérifie si le nombre maximum d'erreurs est atteint.
                {
                    partieTerminee = true;
                    timer.Stop(); // Arrête le chronomètre.
                    MessageBox.Show("Perdu ! Le mot était : " + motADeviner);
                }
            }
        }

        //<!--**************************************** Fin Zone Vérification de la lettre *****************************************************-->

        //<!--**************************************** Zone Affichage du pendu *****************************************************-->

        private void AfficherPendu()
        {
            // Toutes les images du pendu
            Image[] images =
            {
        Img_Pendu1,
        Img_Pendu2,
        Img_Pendu3,
        Img_Pendu4,
        Img_Pendu5,
        Img_Pendu6,
        Img_Pendu7
    };

            // Cacher toutes les images sauf celle correspondant aux erreurs
            for (int i = 0; i < images.Length; i++)
            {
                if (i == erreurs)
                {
                    images[i].Visibility = Visibility.Visible; //Permet d'afficher ou de cacher une image.
                }
                else
                {
                    images[i].Visibility = Visibility.Collapsed;
                }
            }
        }

        //<!--**************************************** Fin Zone Affichage du pendu *****************************************************-->

        //<!--**************************************** Zone Gestion du clic sur les lettres *****************************************************-->

        private void bouton_lettre_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;

            char lettre = char.ToLower(bouton.Content.ToString()[0]);

            VerifierLettre(lettre, bouton);
        }

        //<!--**************************************** Fin Zone Gestion du clic sur les lettres *****************************************************-->

        //<!--**************************************** Zone Nouveau mot (bouton) *****************************************************-->

        private void bouton_nouveauMot_click(object sender, RoutedEventArgs e)
        {
            NouveauMot();

        }
        //<!--**************************************** Fin Zone Nouveau mot (bouton) *****************************************************-->

    }
}