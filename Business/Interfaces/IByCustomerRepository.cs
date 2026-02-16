using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Business.Interfaces
{
    public interface IByCustomerRepository<T>
    {
        /// <summary>
        /// get the entities that are related to the customer id
        /// </summary>
        /// <param name="id"></param> the customer id
        /// <returns></returns> list of entities of type T
        List<T>? GetByCustomerId(int id);
        /// <summary>
        /// get the entities that are related to the customer id, that applies the predicate
        /// </summary>
        /// <param name="id"></param> the customer id
        /// <param name="predicate"></param> the filteration predicate
        /// <returns></returns> list of entities of type T
        List<T>? GetByCustomerIdFiltered(int id, Expression<Func<T, bool>> predicate);
    }
}
