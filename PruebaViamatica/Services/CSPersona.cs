using PruebaViamatica.Datos;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Services
{
    public class CSPersona
    {

        private readonly DBAppContext _context;

        private CDPersona cdPersona;

        public CSPersona(DBAppContext context)
        {
            _context = context;
            cdPersona = new CDPersona(_context);
        }

        public bool validarIdentificacion(Persona persona)
        {
            bool tieneCantCar = false;
            bool tieneSoloNum = false;
            bool tieneCarRepet4 = false;
            int numero;

            //Valida cantidad de caracteres identificacion sean 10
            if (persona.Identificacion.Length == 10)
            {
                tieneCantCar = true;
            }
            //Valida solo numeros
            foreach(char c in persona.Identificacion)
            {
                if (char.IsDigit(c))
                {
                    tieneSoloNum = true;
                }
                else tieneSoloNum = false;
            }
            /*if( int.TryParse(persona.Identificacion, out numero)) {
                tieneSoloNum = true;
            }*/

            //Valida cantidad caracteres repetidos max 3;
            char previousChar='x';
            int cantCharRep = 1;
            foreach(char c in persona.Identificacion)
            {
                if(previousChar =='x') {
                    previousChar = c;
                }
                else
                {
                    if (c == previousChar )
                    {
                      cantCharRep++;
                        if (cantCharRep >= 4)
                        {
                            break;
                        }
                        previousChar = c;

                    }
                    else
                    {
                        previousChar = c;
                    }
                }
            }
            if (cantCharRep >= 4)
            {
                tieneCarRepet4 = true;
            }
            if (tieneCantCar && tieneSoloNum && !tieneCarRepet4)
            {
                return true;
            }
            else return false;

        }

        public Persona addPersona(Persona persona)
        {
            return cdPersona.addPersona(persona);
        }

        public Persona actualizarPersona(Persona persona)
        {
            return cdPersona.actualizarPersona(persona);
        }


    }
}
