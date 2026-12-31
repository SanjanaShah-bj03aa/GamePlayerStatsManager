using GamePlayerStatsManager.Logging;
using GamePlayerStatsManager.Managers;
using GamePlayerStatsManager.Repositories;
using GamePlayerStatsManager.Reports;
using GamePlayerStatsManager.Storage;
using GamePlayerStatsManager.UI;

var storage = new JsonFileStorage();
var logger = new FileLogger();

var playerRepository = new PlayerRepository(storage);
var gameRepository = new GameRepository(storage);
var statsRepository = new StatsRepository(storage);

var playerManager = new PlayerManager(playerRepository, logger);
var gameManager = new GameLibraryManager(gameRepository, logger);
var gameplayManager = new GameplayManager(playerRepository, gameRepository, statsRepository, logger);

var mostActiveReport = new MostActiveReport(statsRepository);
var highestScoreReport = new HighestScoreReport(statsRepository);

var menu = new MainMenu(playerManager, gameManager, gameplayManager, mostActiveReport, highestScoreReport);
menu.Run();




