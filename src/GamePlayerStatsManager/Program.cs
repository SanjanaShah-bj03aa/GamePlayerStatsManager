using GamePlayerStatsManager.Logging;


var logger = new FileLogger();
logger.LogAction("first test");
logger.LogError("second test");