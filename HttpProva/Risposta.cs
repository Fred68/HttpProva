using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpProva
{
	public class Risposta
	{
		public string full { get; private set; }        // Stringa con la risposta completa (da pagina PHP)

		public Risposta()
		{
			full = string.Empty;
		}

		public override string ToString()
		{
			return $"{full}";
		}

		public void SetRisposta(string res)
		{
			full = res;
		}

	}
}
