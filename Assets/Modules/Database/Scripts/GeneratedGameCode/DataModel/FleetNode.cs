//-------------------------------------------------------------------------------
//                                                                               
//    This code was automatically generated.                                     
//    Changes to this file may cause incorrect behavior and will be lost if      
//    the code is regenerated.                                                   
//                                                                               
//-------------------------------------------------------------------------------

using System.Linq;
using GameDatabase.Enums;
using GameDatabase.Serializable;
using GameDatabase.Model;
using CodeWriter.ExpressionParser;

namespace GameDatabase.DataModel
{
	public abstract partial class FleetNode : IDefaultVariablesResolver
	{
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

		public static FleetNode Create(FleetNodeSerializable serializable, Database.Loader loader)
		{
			if (serializable == null) return DefaultValue;

			switch (serializable.Type)
		    {
				case FleetNodeType.Empty:
					return new FleetNode_Empty(serializable, loader);
				case FleetNodeType.Group:
					return new FleetNode_Group(serializable, loader);
				case FleetNodeType.RandomShips:
					return new FleetNode_RandomShips(serializable, loader);
				case FleetNodeType.SpecificShips:
					return new FleetNode_SpecificShips(serializable, loader);
				case FleetNodeType.Fleet:
					return new FleetNode_Fleet(serializable, loader);
				default:
                    throw new DatabaseException("FleetNode: Invalid content type - " + serializable.Type);
			}
		}

		public abstract T Create<T>(IFleetNodeFactory<T> factory);

		protected FleetNode(FleetNodeSerializable serializable, Database.Loader loader)
		{
			var variableResolver = GetVariableResolver();
			Type = serializable.Type;
			LevelBonus = Utilites.MathEx.Clamp(serializable.LevelBonus, -10000, 10000);

			OnDataDeserialized(serializable, loader);
		}

		protected abstract IVariableResolver GetVariableResolver();

		protected abstract class BaseVariableResolver : IVariableResolver
		{
			protected abstract FleetNode Context { get; }

			public virtual IFunction<Variant> ResolveFunction(string name)
            {
				return ((IVariableResolver)Context).ResolveFunction(name);
			}

			public virtual Expression<Variant> ResolveVariable(string name)
			{
				if (name == "LevelBonus") return GetLevelBonus;
				return ((IVariableResolver)Context).ResolveVariable(name);
			}

			private Variant GetLevelBonus() => Context.LevelBonus;
		}

		public FleetNodeType Type { get; private set; }
		public int LevelBonus { get; private set; }

		public static FleetNode DefaultValue { get; private set; } = Create(new(), null);
	}

	public interface IFleetNodeFactory<T>
    {
	    T Create(FleetNode_Empty content);
	    T Create(FleetNode_Group content);
	    T Create(FleetNode_RandomShips content);
	    T Create(FleetNode_SpecificShips content);
	    T Create(FleetNode_Fleet content);
    }

    public partial class FleetNode_Empty : FleetNode
    {
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

  		public FleetNode_Empty(FleetNodeSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			var variableResolver = GetVariableResolver();

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IFleetNodeFactory<T> factory)
        {
            return factory.Create(this);
        }


		private IVariableResolver _iVariableResolver;
		protected override IVariableResolver GetVariableResolver() {
			if(_iVariableResolver == null)
				_iVariableResolver = new VariableResolver(this);
			return _iVariableResolver;
		}

		private class VariableResolver : BaseVariableResolver
		{
			private FleetNode_Empty _context;
			
			protected override FleetNode Context => _context;

			public VariableResolver(FleetNode_Empty context)
			{
				_context = context;
			}

			public override IFunction<Variant> ResolveFunction(string name)
            {
				return base.ResolveFunction(name);
			}

			public override Expression<Variant> ResolveVariable(string name)
			{
				return base.ResolveVariable(name);
			}

		}

    }
    public partial class FleetNode_Group : FleetNode
    {
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

  		public FleetNode_Group(FleetNodeSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			var variableResolver = GetVariableResolver();
			Shuffle = serializable.Shuffle;
			Nodes = new ImmutableCollection<FleetNode>(serializable.Nodes?.Select(item => FleetNode.Create(item, loader)));

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IFleetNodeFactory<T> factory)
        {
            return factory.Create(this);
        }

		public bool Shuffle { get; private set; }
		public ImmutableCollection<FleetNode> Nodes { get; private set; }

		private IVariableResolver _iVariableResolver;
		protected override IVariableResolver GetVariableResolver() {
			if(_iVariableResolver == null)
				_iVariableResolver = new VariableResolver(this);
			return _iVariableResolver;
		}

		private class VariableResolver : BaseVariableResolver
		{
			private FleetNode_Group _context;
			
			protected override FleetNode Context => _context;

			public VariableResolver(FleetNode_Group context)
			{
				_context = context;
			}

			public override IFunction<Variant> ResolveFunction(string name)
            {
				return base.ResolveFunction(name);
			}

			public override Expression<Variant> ResolveVariable(string name)
			{
				if (name == "Shuffle") return GetShuffle;
				return base.ResolveVariable(name);
			}

			private Variant GetShuffle() => _context.Shuffle;
		}

    }
    public partial class FleetNode_RandomShips : FleetNode
    {
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

  		public FleetNode_RandomShips(FleetNodeSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			var variableResolver = GetVariableResolver();
			_amount = new Expressions.IntToInt(serializable.Amount, 0, 2147483647, variableResolver) { ParamName1 = "level" };
			Amount = _amount.Evaluate;
			Unique = serializable.Unique;
			Requirement = BuildRequirement.Create(serializable.Requirement, loader);

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IFleetNodeFactory<T> factory)
        {
            return factory.Create(this);
        }

		private readonly Expressions.IntToInt _amount;
		public delegate int AmountDelegate(int level);
		public AmountDelegate Amount { get; private set; }
		public bool Unique { get; private set; }
		public BuildRequirement Requirement { get; private set; }

		private IVariableResolver _iVariableResolver;
		protected override IVariableResolver GetVariableResolver() {
			if(_iVariableResolver == null)
				_iVariableResolver = new VariableResolver(this);
			return _iVariableResolver;
		}

		private class VariableResolver : BaseVariableResolver
		{
			private FleetNode_RandomShips _context;
			
			protected override FleetNode Context => _context;

			public VariableResolver(FleetNode_RandomShips context)
			{
				_context = context;
			}

			public override IFunction<Variant> ResolveFunction(string name)
            {
				if (name == "Amount") return _context._amount;
				return base.ResolveFunction(name);
			}

			public override Expression<Variant> ResolveVariable(string name)
			{
				if (name == "Unique") return GetUnique;
				return base.ResolveVariable(name);
			}

			private Variant GetUnique() => _context.Unique;
		}

    }
    public partial class FleetNode_SpecificShips : FleetNode
    {
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

  		public FleetNode_SpecificShips(FleetNodeSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			var variableResolver = GetVariableResolver();
			Shuffle = serializable.Shuffle;
			Builds = new ImmutableCollection<ShipBuild>(serializable.Builds?.Select(item => loader.GetShipBuild(new ItemId<ShipBuild>(item), true)));

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IFleetNodeFactory<T> factory)
        {
            return factory.Create(this);
        }

		public bool Shuffle { get; private set; }
		public ImmutableCollection<ShipBuild> Builds { get; private set; }

		private IVariableResolver _iVariableResolver;
		protected override IVariableResolver GetVariableResolver() {
			if(_iVariableResolver == null)
				_iVariableResolver = new VariableResolver(this);
			return _iVariableResolver;
		}

		private class VariableResolver : BaseVariableResolver
		{
			private FleetNode_SpecificShips _context;
			
			protected override FleetNode Context => _context;

			public VariableResolver(FleetNode_SpecificShips context)
			{
				_context = context;
			}

			public override IFunction<Variant> ResolveFunction(string name)
            {
				return base.ResolveFunction(name);
			}

			public override Expression<Variant> ResolveVariable(string name)
			{
				if (name == "Shuffle") return GetShuffle;
				return base.ResolveVariable(name);
			}

			private Variant GetShuffle() => _context.Shuffle;
		}

    }
    public partial class FleetNode_Fleet : FleetNode
    {
		partial void OnDataDeserialized(FleetNodeSerializable serializable, Database.Loader loader);

  		public FleetNode_Fleet(FleetNodeSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			var variableResolver = GetVariableResolver();
			Fleet = loader?.GetFleet(new ItemId<Fleet>(serializable.Fleet)) ?? Fleet.DefaultValue;
			if (loader != null && Fleet == null)
			    throw new DatabaseException("MutableObjectTemplate.Fleet cannot be null - " + serializable.Fleet);

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IFleetNodeFactory<T> factory)
        {
            return factory.Create(this);
        }

		public Fleet Fleet { get; private set; }

		private IVariableResolver _iVariableResolver;
		protected override IVariableResolver GetVariableResolver() {
			if(_iVariableResolver == null)
				_iVariableResolver = new VariableResolver(this);
			return _iVariableResolver;
		}

		private class VariableResolver : BaseVariableResolver
		{
			private FleetNode_Fleet _context;
			
			protected override FleetNode Context => _context;

			public VariableResolver(FleetNode_Fleet context)
			{
				_context = context;
			}

			public override IFunction<Variant> ResolveFunction(string name)
            {
				return base.ResolveFunction(name);
			}

			public override Expression<Variant> ResolveVariable(string name)
			{
				return base.ResolveVariable(name);
			}

		}

    }

}

