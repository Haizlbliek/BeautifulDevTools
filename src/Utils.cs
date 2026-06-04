namespace BetterDevTools;

public static class Utils {
	public static void VisitNodes(DevInterface.DevUINode node, Action<DevInterface.DevUINode> nodeAction) {
		if (node == null)
			return;

		nodeAction(node);
		node.subNodes.ForEach(node => VisitNodes(node, nodeAction));
	}

	public static void OptionalVisitNodes(DevInterface.DevUINode node, Func<DevInterface.DevUINode, bool> nodeAction) {
		if (node == null)
			return;

		if (!nodeAction(node))
			return;

		node.subNodes.ForEach(node => OptionalVisitNodes(node, nodeAction));
	}

	public static bool AnyNode(DevInterface.DevUINode node, Func<DevInterface.DevUINode, bool> nodeAction) {
		if (node == null)
			return false;

		return nodeAction(node) || node.subNodes.Any(node => AnyNode(node, nodeAction));
	}

	public static T[] SelectNodes<T>(DevInterface.DevUINode node, Func<DevInterface.DevUINode, T[]> nodeAction) {
		if (node == null)
			return [];

		return [
			.. nodeAction(node),
			.. node.subNodes.SelectMany(node => SelectNodes(node, nodeAction)),
		];
	}

	public static bool IsModActive(string modId) {
		return ModManager.ActiveMods.Any(mod => mod.id == modId);
	}
}