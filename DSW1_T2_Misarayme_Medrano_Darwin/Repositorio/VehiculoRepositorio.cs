using System.Data;
using DSW1_T2_Misarayme_Medrano_Darwin.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_Misarayme_Medrano_Darwin.Repositorio
{
    public class VehiculoRepositorio : IVehiculoRepositorio
    {
        private readonly string _cadenaConexion;

        public VehiculoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("cn")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'cn'.");
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            var lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_ListarVehiculos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(MapearVehiculo(dr));
                    }
                }
            }
            return lista;
        }

        public IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo)
        {
            var lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_BuscarVehiculos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Marca", marca ?? string.Empty);
                cmd.Parameters.AddWithValue("@Modelo", modelo ?? string.Empty);
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(MapearVehiculo(dr));
                    }
                }
            }
            return lista;
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            Vehiculo? vehiculo = null;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_ObtenerVehiculoPorId", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        vehiculo = MapearVehiculo(dr);
                    }
                }
            }
            return vehiculo;
        }

        public bool RegistrarVehiculo(Vehiculo vehiculo)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarVehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa.ToUpper());
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);
                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarVehiculo(Vehiculo vehiculo)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarVehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", vehiculo.Id);
                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa.ToUpper());
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);
                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarVehiculo(int id)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarVehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static Vehiculo MapearVehiculo(SqlDataReader dr)
        {
            return new Vehiculo
            {
                Id = Convert.ToInt32(dr["Id"]),
                Placa = dr["Placa"].ToString() ?? string.Empty,
                Marca = dr["Marca"].ToString() ?? string.Empty,
                Modelo = dr["Modelo"].ToString() ?? string.Empty,
                Anio = Convert.ToInt32(dr["Anio"]),
                Precio = Convert.ToDecimal(dr["Precio"]),
                Estado = dr["Estado"].ToString() ?? string.Empty
            };
        }
    }
}