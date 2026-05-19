using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Repository
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        bool Add(Patient patient, out bool copyinserted, out bool statusupdated, out bool doctorfound);

        bool Update(object id ,T item);
        bool Delete(object id);
        T Find(object id);

    }
}
