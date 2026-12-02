using Hospital.DataAccessLayer;
using Hospital.DataAccessLayer.EF;
using Hospital.Model;
using Ninject.Modules;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Модуль конфигурации IoC-контейнера Ninject.
    /// Сопоставляет абстракции с конкретными реализациями:
    /// <see cref="IRepository{T}"/> -> <see cref="EntityRepository{T}"/>,
    /// <see cref="IModel"/> -> <see cref="Logic"/>.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Регистрирует зависимости бизнес-логики.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Doctor>>()
                .To<EntityRepository<Doctor>>()
                .InSingletonScope();

            Bind<BusinessFunctions>()
                .ToSelf();

            // Singleton: Presenter подписывается на DataChanged
            // именно того экземпляра Logic, который изменяет данные.
            Bind<IModel>()
                .To<Logic>()
                .InSingletonScope();
        }
    }
}
