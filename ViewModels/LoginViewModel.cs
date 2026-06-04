using CommunityToolkit.Mvvm.ComponentModel;
using PharmaStock_1._0.Services;

namespace PharmaStock_1._0.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ServiceUtilisateur _service;

        [ObservableProperty]
        private string nom = "";

        [ObservableProperty]
        private string erreur = "";

        [ObservableProperty]
        private bool aErreur;

        public LoginViewModel()
        {
            _service = new ServiceUtilisateur(DatabaseService.Default);
        }

        /// <summary>Tente la connexion ; le mot de passe vient du PasswordBox (non bindable).</summary>
        public bool TryConnexion(string motDePasse)
        {
            Erreur = "";
            AErreur = false;

            if (string.IsNullOrWhiteSpace(Nom))
            {
                Erreur = "Veuillez saisir un identifiant.";
                AErreur = true;
                return false;
            }

            var user = _service.Authentifier(Nom.Trim(), motDePasse);
            if (user == null)
            {
                Erreur = "Identifiant ou mot de passe incorrect.";
                AErreur = true;
                return false;
            }

            Session.CurrentUser = user;
            return true;
        }
    }
}
