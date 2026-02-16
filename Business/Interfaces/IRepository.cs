using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Business.Interfaces
{
    public interface IRepository<T>
    {        
        /// <summary>
        /// Adds the specified entity to the collection.
        /// </summary>
        /// <param name="entity">The entity to add to the collection. Cannot be null.</param>
        public void Add(T entity);

        /// <summary>
        /// Adds a range of entities to the collection.
        /// </summary>
        /// <param name="entities">The collection of entities to add. Cannot be null.</param>
        public void AddRange(IEnumerable<T> entities);

        /// <summary>
        /// Retrieves an entity of type T by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity to retrieve.</param>
        /// <returns>The entity of type T with the specified identifier, or the default value for type T if no entity is found.</returns>
        public T? Get(int id);

        /// <summary>
        /// applys a custom filter to find the entity type ot T
        /// </summary>
        /// <param name="predicate"></param> the predicate to apply 
        /// <returns></returns> returns the entity of T matches the creatria or null if not found.
        public T? Get(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Updates the specified entity in the data store.
        /// </summary>
        /// <param name="entity">The entity to update. Cannot be null.</param>
        public void Update(T entity);

        /// <summary>
        /// Deletes an entity of type T by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the entity to retrieve.</param>
        public void Delete(int id);
    }
}
