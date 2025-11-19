using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	public class EditorBlueprintCatalogModel : IEditorBlueprintCatalogModel, IDisposable
	{
#region IBlueprintCatalogModel Implementation
		/// <inheritdoc />
		public IEvent OnDataReloaded => dataCatalog.OnDataReloaded;

		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnBlueprintCreated => dataCatalog.OnBlueprintCreated;

		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnBlueprintDeleted => dataCatalog.OnBlueprintDeleted;

		/// <inheritdoc />
		public IEnumerable<IInvalidComponentModel> InvalidComponents => dataCatalog.InvalidComponents;
		/// <inheritdoc />
		public IEnumerable<IMissingComponentModel> MissingComponents => dataCatalog.MissingComponents;

		/// <inheritdoc />
		public IBlueprintModel GetBlueprint(BlueprintId id)
		{
			return dataCatalog.GetBlueprint(id);
		}

		/// <inheritdoc />
		public bool TryGetBlueprint(BlueprintId id, out IBlueprintModel blueprint)
		{
			return dataCatalog.TryGetBlueprint(id, out blueprint);
		}

		/// <inheritdoc />
		public IEnumerable<IBlueprintModel> GetBlueprints(
			BlueprintSearchFilter searchFilter = BlueprintSearchFilter.All)
		{
			return dataCatalog.GetBlueprints(searchFilter);
		}

		/// <inheritdoc />
		public bool HasBlueprintWithName(string name)
		{
			return dataCatalog.HasBlueprintWithName(name);
		}

		/// <inheritdoc />
		public bool HasBlueprintWithId(BlueprintId id)
		{
			return dataCatalog.HasBlueprintWithId(id);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint()
		{
			return dataCatalog.CreateBlueprint();
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint(IBlueprintModel parentBlueprint)
		{
			return dataCatalog.CreateBlueprint(parentBlueprint);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint(IBlueprintModel parentBlueprint, string blueprintName)
		{
			return dataCatalog.CreateBlueprint(parentBlueprint, blueprintName);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateVariant(IBlueprintModel parent)
		{
			return dataCatalog.CreateVariant(parent);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateVariant(IBlueprintModel parent, VariantId variantId)
		{
			return dataCatalog.CreateVariant(parent, variantId);
		}

		/// <inheritdoc />
		public IBlueprintModel DuplicateBlueprint(IBlueprintModel blueprint)
		{
			return dataCatalog.CreateVariant(blueprint);
		}

		/// <inheritdoc />
		public void DeleteBlueprint(IBlueprintModel blueprint)
		{
			dataCatalog.DeleteBlueprint(blueprint);
		}

		/// <inheritdoc />
		public void Reload()
		{
			foreach (BlueprintTestHub blueprintTestHub in testHubsByBlueprint.Values)
			{
				blueprintTestHub.Clear();
			}
			testHubsByBlueprint.Clear();

			dataCatalog.Reload();
		}

		/// <inheritdoc />
		public void Resolve()
		{
			dataCatalog.Resolve();
		}
#endregion

		/// <inheritdoc />
		public IEvent<TestState> OnTestStateChanged => onTestStateChanged;
		private readonly MultiRegisterEvent<TestState> onTestStateChanged = new();

		/// <inheritdoc />
		public IEvent<float> OnTestProgressChanged => onTestProgressChanged;
		private readonly MultiRegisterEvent<float> onTestProgressChanged = new();

		/// <inheritdoc />
		public int FailedTestAmount => testSession.FailedTestsAmount;

		/// <inheritdoc />
		public TestState TestState
		{
			get => testState;
			set
			{
				testState = value;
				onTestStateChanged.Invoke(value);
			}
		}
		private TestState testState;

		/// <inheritdoc />
		public IEnumerable<IBlueprintTestReport> TestReports => testSession.TestReports;

		private readonly BlueprintCatalogModel dataCatalog;
		private readonly IAsyncTestSession testSession;

		private readonly Dictionary<IBlueprintModel, BlueprintTestHub> testHubsByBlueprint = new();

		public EditorBlueprintCatalogModel(BlueprintCatalogModel dataCatalog, BlueprintTestFramework testFramework)
		{
			this.dataCatalog = dataCatalog;
			testSession = testFramework.CreateAsyncTestSession();

			testSession.OnStateChanged.Register(SessionStateChanged);
			testSession.OnProgressChanged.Register(onTestProgressChanged.Invoke);

			dataCatalog.OnDataReloaded.Register(DataReloaded);
			dataCatalog.OnBlueprintCreated.Register(BlueprintCreated);
			dataCatalog.OnBlueprintDeleted.Register(BlueprintDeleted);
			dataCatalog.OnBlueprintBecameDirty.Register(BlueprintBecameDirty);

			RunTests();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			testSession.OnStateChanged.Unregister(SessionStateChanged);
			testSession.OnProgressChanged.Unregister(onTestProgressChanged.Invoke);

			dataCatalog.OnDataReloaded.Unregister(DataReloaded);
			dataCatalog.OnBlueprintCreated.Unregister(BlueprintCreated);
			dataCatalog.OnBlueprintDeleted.Unregister(BlueprintDeleted);
			dataCatalog.OnBlueprintBecameDirty.Unregister(BlueprintBecameDirty);
		}

		/// <inheritdoc />
		public IBlueprintTestHub GetBlueprintTestHub(IBlueprintModel blueprint)
		{
			if (testHubsByBlueprint.TryGetValue(blueprint, out BlueprintTestHub blueprintTestHub))
			{
				return blueprintTestHub;
			}

			var newTestHub = new BlueprintTestHub(blueprint, testSession);
			testHubsByBlueprint.Add(blueprint, newTestHub);
			return newTestHub;
		}

		/// <inheritdoc />
		public void RunTests()
		{
			testSession.StartTests(dataCatalog.GetBlueprints());
		}

		private void SessionStateChanged(TestSessionState sessionState)
		{
			switch (sessionState)
			{
				case TestSessionState.Initial:
					TestState = TestState.NoTests;
					break;
				case TestSessionState.Running:
					TestState = TestState.TestsRunning;
					break;
				case TestSessionState.Finished:
					TestState = testSession.FailedTestsAmount > 0 ? TestState.TestsFailed : TestState.TestsSucceed;
					break;
			}
		}

		private void BlueprintCreated(IBlueprintModel blueprint)
		{
			RunTests();
		}

		private void BlueprintDeleted(IBlueprintModel blueprint)
		{
			if (testHubsByBlueprint.TryGetValue(blueprint, out BlueprintTestHub blueprintTestHub))
			{
				blueprintTestHub.Clear();
				testHubsByBlueprint.Remove(blueprint);
			}

			RunTests();
		}

		private void BlueprintBecameDirty(IBlueprintModel blueprint)
		{
			RunTests();
		}

		private void DataReloaded()
		{
			RunTests();
		}
	}
}
