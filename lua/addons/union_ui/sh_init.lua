UnionFramework.Modules.Register("union_ui", {
	version = "0.1.0",
	apiVersion = UnionFramework.API_VERSION,
	dependencies = { "union_framework" },
})

UnionFramework.UI = UnionFramework.UI or {}

UnionFramework.Modules.Initialize("union_ui", "shared", function()
	UnionFramework.Log.Info("ui", "shared module ready; UI contracts are not implemented yet")
end)
