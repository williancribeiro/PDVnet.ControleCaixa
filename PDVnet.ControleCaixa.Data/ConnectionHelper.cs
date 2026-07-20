using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace PDVnet.ControleCaixa.Data
{
    internal static class ConnectionHelper
    {
        internal static SqlConnection CriarConexao()
        {
            string? connectionString =
                ConfigurationManager
                    .ConnectionStrings["PDVnetControleCaixa"]?
                    .ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "A ConnectionString 'PDVnetControleCaixa' não foi encontrada.");
            }

            return new SqlConnection(connectionString);
        }

    }
}
