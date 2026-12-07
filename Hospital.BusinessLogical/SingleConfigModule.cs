using Hospital.DataAccessLayer;
using Hospital.DataAccessLayer.EF;
using Hospital.Model;
using Ninject.Modules;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Модуль конфигурации IoC-контейнера Ninject.
    /// Сопоставляет абстракции с конкретными реализациями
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

            Bind<IModel>()
                .To<Logic>()
                .InSingletonScope();
        }
    }
}
