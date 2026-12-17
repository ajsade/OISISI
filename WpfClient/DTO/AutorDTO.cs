using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace WpfClient.DTO
    {
        // Po uzoru na VehicleDTO.cs iz CRUDExample, vezbe 5.
        public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
        {
            public int Id { get; set; }

            private string ime = "";
            public string Ime
            {
                get { return ime; }
                set
                {
                    if (value != ime)
                    {
                        ime = value;
                        OnPropertyChanged("Ime");
                    }
                }
            }

            private string prezime = "";
            public string Prezime
            {
                get { return prezime; }
                set
                {
                    if (value != prezime)
                    {
                        prezime = value;
                        OnPropertyChanged("Prezime");
                    }
                }
            }

            private string brojLicneKarte = "";
            public string BrojLicneKarte
            {
                get { return brojLicneKarte; }
                set
                {
                    if (value != brojLicneKarte)
                    {
                        brojLicneKarte = value;
                        OnPropertyChanged("BrojLicneKarte");
                    }
                }
            }

            private DateTime? datumRodjenja;
            public DateTime? DatumRodjenja
            {
                get { return datumRodjenja; }
                set
                {
                    if (value != datumRodjenja)
                    {
                        datumRodjenja = value;
                        OnPropertyChanged("DatumRodjenja");
                    }
                }
            }

            private string email = "";
            public string Email
            {
                get { return email; }
                set
                {
                    if (value != email)
                    {
                        email = value;
                        OnPropertyChanged("Email");
                    }
                }
            }

        private string telefon = "";
        public string Telefon
        {
            get { return telefon; }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }

        private string ulica = "";
        public string Ulica
        {
            get { return ulica; }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private string broj = "";
        public string Broj
        {
            get { return broj; }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad = "";
        public string Grad
        {
            get { return grad; }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }

        private string drzava = "";
        public string Drzava
        {
            get { return drzava; }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }

        private string godineIskustva = "";
        public string GodineIskustva
        {
            get { return godineIskustva; }
            set
            {
                if (value != godineIskustva)
                {
                    godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        public AutorDTO(Autor autor)
            {
                Id = autor.Id;
                ime = autor.Ime;
                prezime = autor.Prezime;
                brojLicneKarte = autor.BrojLicneKarte;
                datumRodjenja = autor.DatumRodjenja;
                email = autor.Email;
                telefon = autor.Telefon;
                ulica = autor.Adresa.Ulica;
                broj = autor.Adresa.Broj;
                grad = autor.Adresa.Grad;
                drzava = autor.Adresa.Drzava;
                godineIskustva = autor.GodineIskustva.ToString();
        }

        public AutorDTO()
        {

        }

        // Po uzoru na ToVehicle() iz ValidationExample, vezbe 8.
        public Autor ToAutor()
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime,
                Prezime = Prezime,
                BrojLicneKarte = BrojLicneKarte,
                DatumRodjenja = DatumRodjenja!.Value,
                Telefon = Telefon,
                Email = Email,
                GodineIskustva = int.Parse(GodineIskustva),
                Adresa = new Adresa
                {
                    Ulica = Ulica,
                    Broj = Broj,
                    Grad = Grad,
                    Drzava = Drzava
                }
            };
        }

        // Validacija po uzoru na ValidationExample, vezbe 8.
        public string Error => string.Empty;

        private string ProveriTekst(string vrednost)
        {
            if (string.IsNullOrWhiteSpace(vrednost))
                return "Polje je obavezno.";

            if (vrednost.Contains('|') || vrednost.Contains('\n')
                || vrednost.Contains('\r'))
                return "Unos sadrzi nedozvoljene znakove.";

            return string.Empty;
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Ime":
                        return ProveriTekst(Ime);
                    case "Prezime":
                        return ProveriTekst(Prezime);
                    case "BrojLicneKarte":
                        return ProveriTekst(BrojLicneKarte);
                    case "Telefon":
                        return ProveriTekst(Telefon);
                    case "Ulica":
                        return ProveriTekst(Ulica);
                    case "Broj":
                        return ProveriTekst(Broj);
                    case "Grad":
                        return ProveriTekst(Grad);
                    case "Drzava":
                        return ProveriTekst(Drzava);

                    case "Email":
                        if (ProveriTekst(Email) != string.Empty)
                            return ProveriTekst(Email);

                        if (!Regex.IsMatch(Email,
                            @"^[^@\s]+@[^@.\s]+(\.[^@.\s]+)+$"))
                            return "E-mail adresa nije ispravna.";
                        break;

                    case "DatumRodjenja":
                        if (!DatumRodjenja.HasValue)
                            return "Datum rodjenja je obavezan.";

                        if (DatumRodjenja.Value > DateTime.Today)
                            return "Datum ne moze biti u buducnosti.";
                        break;

                    case "GodineIskustva":
                        if (!int.TryParse(GodineIskustva, out int godine)
                            || godine < 0)
                            return "Unesite nenegativan ceo broj.";
                        break;
                }

                return string.Empty;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Ime", "Prezime", "BrojLicneKarte",
            "DatumRodjenja", "Telefon", "Email",
            "Ulica", "Broj", "Grad", "Drzava",
            "GodineIskustva"
        };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != string.Empty)
                        return false;
                }

                return true;
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

            protected virtual void OnPropertyChanged(string name)
            {
                if (PropertyChanged != null)
                {
                    PropertyChanged(this,
                        new PropertyChangedEventArgs(name));
                    PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
            }
        }
    }


