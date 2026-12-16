using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace WpfClient.DTO
    {
        // Po uzoru na VehicleDTO.cs iz CRUDExample, vezbe 5.
        public class AutorDTO : INotifyPropertyChanged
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

            private DateTime datumRodjenja;
            public DateTime DatumRodjenja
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

            public AutorDTO(Autor autor)
            {
                Id = autor.Id;
                ime = autor.Ime;
                prezime = autor.Prezime;
                brojLicneKarte = autor.BrojLicneKarte;
                datumRodjenja = autor.DatumRodjenja;
                email = autor.Email;
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            protected virtual void OnPropertyChanged(string name)
            {
                if (PropertyChanged != null)
                {
                    PropertyChanged(this,
                        new PropertyChangedEventArgs(name));
                }
            }
        }
    }


