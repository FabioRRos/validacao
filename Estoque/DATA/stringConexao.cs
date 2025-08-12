using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.DATA
{
    internal class StringConexao
    {
        protected string strConnection = "server=localhost;database=sistemavendas;User=root;Password=senhabanco";
        public string GetConnectionString()
        {
            return strConnection;
        }
    }
}
