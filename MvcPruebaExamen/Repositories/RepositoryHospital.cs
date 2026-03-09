using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcPruebaExamen.Data;
using MvcPruebaExamen.Models;

#region VISTAS Y PROCEDIMIENTOS
/*
 CREATE VIEW V_EMPLEADOS_DEPARTAMENTO
AS
	SELECT CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS INT) AS POSICION,
	EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO FROM EMP
GO

CREATE OR ALTER PROCEDURE SP_EMPLEADOS_DEPARTAMENTO(@posicion INT, @idDepartamento INT, @registros INT OUT)
AS
	SELECT @registros = COUNT(EMP_NO) FROM EMP WHERE DEPT_NO = @idDepartamento
	SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO FROM 
	(SELECT CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS INT) AS POSICION,
	EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO FROM EMP WHERE DEPT_NO = @idDepartamento) AS QUERY
	 WHERE QUERY.POSICION = @posicion

GO
 
 */
#endregion

namespace MvcPruebaExamen.Repositories
{
    public class RepositoryHospital
    {
        private HospitalContext context;
        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDepartamentos()
        {
            return await this.context.Departamentos.ToListAsync();
        }

        public async Task<Departamento> FindDepartamentoAsync(int idDepartamento)
        {
            return await this.context.Departamentos.Where(d => d.IdDepartamento == idDepartamento).FirstOrDefaultAsync();
        }

        public async Task<EmpleadosDepartamento> GetEmpleadosDepartamentoOutAsync(int posicion, int idDepartamento)
        {
            string sql = "SP_EMPLEADOS_DEPARTAMENTO @posicion, @idDepartamento, @registros out";
            SqlParameter paramPosicion = new SqlParameter("@posicion", posicion);
            SqlParameter paramIdDepartamento = new SqlParameter("@idDepartamento", idDepartamento);
            SqlParameter paramRegistros = new SqlParameter("@registros", 0);
            paramRegistros.Direction = System.Data.ParameterDirection.Output;
            paramRegistros.DbType = System.Data.DbType.Int32;
            var consulta = this.context.Empleados.FromSqlRaw(sql, paramPosicion, paramIdDepartamento, paramRegistros);
            List<Empleado> empleados = await consulta.ToListAsync();
            int numRegistros = (int)paramRegistros.Value;
            Departamento departamento = await this.FindDepartamentoAsync(idDepartamento);
            return new EmpleadosDepartamento
            {
                Departamento = departamento,
                Empleados = empleados,
                NumeroRegistros = numRegistros
            };
        }
    }
}
