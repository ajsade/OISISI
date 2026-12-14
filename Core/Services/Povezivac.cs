using Core.Models;

namespace Core.Services
{
    // Pri ucitavanju iz fajlova svaki objekat zna samo ID-jeve svojih veza.
    // Ova klasa prodje kroz sve liste i ID-jeve zamijeni pravim objektima.
    // Poziva se JEDNOM, u Program.cs, nakon sto su svi DAO-ovi ucitali svoje fajlove.
    public static class Povezivac
    {
        public static void PoveziSve(
            List<Autor> autori,
            List<Knjiga> knjige,
            List<Izdavac> izdavaci,
            List<Posetilac> posetioci,
            List<Kupovina> kupovine)
        {
            Dictionary<int, Autor> autorPoId = autori.ToDictionary(a => a.Id);
            Dictionary<int, Knjiga> knjigaPoId = knjige.ToDictionary(k => k.Id);
            Dictionary<int, Izdavac> izdavacPoId = izdavaci.ToDictionary(i => i.Id);
            Dictionary<int, Posetilac> posetilacPoId = posetioci.ToDictionary(p => p.Id);

            // Knjiga -> autori i izdavac (i obrnuto: autor.Knjige, izdavac.Knjige)
            foreach (Knjiga knjiga in knjige)
            {
                foreach (int autorId in knjiga.UcitaniAutoriIds)
                {
                    if (autorPoId.TryGetValue(autorId, out Autor? autor))
                    {
                        knjiga.Autori.Add(autor);
                        autor.Knjige.Add(knjiga);
                    }
                }

                if (knjiga.UcitanIzdavacId.HasValue &&
                    izdavacPoId.TryGetValue(knjiga.UcitanIzdavacId.Value, out Izdavac? izdavac))
                {
                    knjiga.Izdavac = izdavac;
                    izdavac.Knjige.Add(knjiga);
                }
            }

            // Izdavac -> sef (spisak autora izdavaca se racuna iz njegovih knjiga)
            foreach (Izdavac izdavac in izdavaci)
            {
                if (izdavac.UcitanSefId.HasValue &&
                    autorPoId.TryGetValue(izdavac.UcitanSefId.Value, out Autor? sef))
                {
                    izdavac.Sef = sef;
                }
            }

            // Posetilac -> lista zelja (i obrnuto: knjiga.ListaZelja)
            foreach (Posetilac posetilac in posetioci)
            {
                foreach (int knjigaId in posetilac.UcitanaListaZeljaIds)
                {
                    if (knjigaPoId.TryGetValue(knjigaId, out Knjiga? knjiga))
                    {
                        posetilac.ListaZelja.Add(knjiga);
                        knjiga.ListaZelja.Add(posetilac);
                    }
                }
            }

            // Kupovina -> posetilac i knjiga (i obrnuto: posetilac.Kupovine, knjiga.Kupili)
            foreach (Kupovina kupovina in kupovine)
            {
                if (posetilacPoId.TryGetValue(kupovina.UcitanPosetilacId, out Posetilac? posetilac) &&
                    knjigaPoId.TryGetValue(kupovina.UcitanaKnjigaId, out Knjiga? knjiga))
                {
                    kupovina.Posetilac = posetilac;
                    kupovina.Knjiga = knjiga;
                    posetilac.Kupovine.Add(kupovina);

                    if (!knjiga.Kupili.Contains(posetilac))
                    {
                        knjiga.Kupili.Add(posetilac);
                    }
                }
            }
        }
    }
}