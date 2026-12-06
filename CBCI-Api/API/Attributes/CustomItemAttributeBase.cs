using InventorySystem.Items;

namespace CustomItemLib.API.Attributes
{
    /// <summary>
    /// Used for adding custom / built-in components to item definitions.
    /// Initializes a new instance of the <see cref="CustomItemAttribute"/> class.
    /// </summary>
    /// <param name="type">The <see cref="ItemType"/> to serialize.</param>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public sealed class CustomItemAttributeBase : Attribute
    {
        /// <summary>
        /// Gets the attribute's <see cref="ItemInstanceBase"/>.
        /// </summary>
        public object Component { get; }

        public CustomItemAttributeBase(Type componentType)
        {
            Component = Activator.CreateInstance(componentType);
        }

        public CustomItemAttributeBase(Type componentType, params object[] args)
        {
            Component = Activator.CreateInstance(componentType, args: args);
        }
    }
}