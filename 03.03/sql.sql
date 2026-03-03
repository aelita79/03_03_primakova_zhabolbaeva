-- MySQL dump 10.13  Distrib 8.0.36, for Win64 (x86_64)
--
-- Host: cfif31.ru    Database: ISPr25-21_PrimakovaNS_praktika3
-- ------------------------------------------------------
-- Server version	8.0.45-0ubuntu0.24.04.1

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `author`
--

DROP TABLE IF EXISTS `author`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `author` (
  `idauthor` int NOT NULL AUTO_INCREMENT,
  `author_name` varchar(60) NOT NULL,
  PRIMARY KEY (`idauthor`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `author`
--

LOCK TABLES `author` WRITE;
/*!40000 ALTER TABLE `author` DISABLE KEYS */;
INSERT INTO `author` VALUES (1,'А.С. Пушкин'),(2,'М.Ю. Лермонтов'),(3,'Н.В. Гоголь');
/*!40000 ALTER TABLE `author` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `book`
--

DROP TABLE IF EXISTS `book`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `book` (
  `idbook` int NOT NULL AUTO_INCREMENT,
  `name` varchar(60) NOT NULL,
  `author_id` int NOT NULL,
  `cena` decimal(11,2) NOT NULL,
  PRIMARY KEY (`idbook`),
  KEY `book_author_idx` (`author_id`),
  CONSTRAINT `book_author` FOREIGN KEY (`author_id`) REFERENCES `author` (`idauthor`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `book`
--

LOCK TABLES `book` WRITE;
/*!40000 ALTER TABLE `book` DISABLE KEYS */;
INSERT INTO `book` VALUES (1,'Бородино',2,199.00),(2,'Дубровский',1,149.00),(3,'Капитанская дочь',1,139.00),(4,'Медный всадник',1,99.00),(5,'Мертвые души',3,199.00),(6,'Мцыри',2,199.00),(7,'Пикова дама',1,149.00),(8,'Портрет',3,249.00),(9,'Смерть поэта',2,99.00),(10,'Тарас бульба',3,149.00);
/*!40000 ALTER TABLE `book` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `librarian`
--

DROP TABLE IF EXISTS `librarian`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `librarian` (
  `idlibrarian` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(45) NOT NULL,
  `first_name` varchar(45) NOT NULL,
  `patronymic` varchar(45) NOT NULL,
  `login` varchar(45) NOT NULL,
  `password` varchar(45) NOT NULL,
  PRIMARY KEY (`idlibrarian`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `librarian`
--

LOCK TABLES `librarian` WRITE;
/*!40000 ALTER TABLE `librarian` DISABLE KEYS */;
INSERT INTO `librarian` VALUES (1,'Иванова','Олеся','Алексеевна','lesy','lesya_1999'),(2,'Самойлова','Ирина','Анатольевна','irina','irina_2000'),(3,'Соловьев','Артем','Николаевич','artem','irina_2001'),(4,'1','1','1','1','1');
/*!40000 ALTER TABLE `librarian` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `published_books`
--

DROP TABLE IF EXISTS `published_books`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `published_books` (
  `idpublished_books` int NOT NULL AUTO_INCREMENT,
  `book_kode_id` int NOT NULL,
  `librarian_kode_id` int NOT NULL,
  `student_kode_id` int NOT NULL,
  `date_of_issue` date NOT NULL,
  PRIMARY KEY (`idpublished_books`),
  KEY `kode_book_book_idx` (`book_kode_id`),
  KEY `LIB_KODE_LIB_idx` (`librarian_kode_id`),
  KEY `stud_kode_stud_idx` (`student_kode_id`),
  CONSTRAINT `kode_book_book` FOREIGN KEY (`book_kode_id`) REFERENCES `book` (`idbook`),
  CONSTRAINT `LIB_KODE_LIB` FOREIGN KEY (`librarian_kode_id`) REFERENCES `librarian` (`idlibrarian`),
  CONSTRAINT `stud_kode_stud` FOREIGN KEY (`student_kode_id`) REFERENCES `students` (`idstudents`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `published_books`
--

LOCK TABLES `published_books` WRITE;
/*!40000 ALTER TABLE `published_books` DISABLE KEYS */;
INSERT INTO `published_books` VALUES (1,1,1,1,'2020-05-07'),(2,4,1,2,'2020-05-08'),(3,7,1,3,'2020-05-09'),(4,9,2,4,'2020-05-10'),(5,3,2,5,'2020-05-11'),(6,6,2,6,'2020-05-12'),(7,8,3,7,'2020-05-13'),(8,5,3,8,'2020-05-14'),(9,10,3,9,'2020-05-15'),(10,2,3,10,'2020-05-16');
/*!40000 ALTER TABLE `published_books` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `students`
--

DROP TABLE IF EXISTS `students`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `students` (
  `idstudents` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(45) NOT NULL,
  `first_name` varchar(45) NOT NULL,
  `surname` varchar(45) NOT NULL,
  `class` varchar(45) NOT NULL,
  `numder` bigint NOT NULL,
  PRIMARY KEY (`idstudents`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `students`
--

LOCK TABLES `students` WRITE;
/*!40000 ALTER TABLE `students` DISABLE KEYS */;
INSERT INTO `students` VALUES (1,'Кузьмин','Дмитрий','Александрович','4-А',79879991122),(2,'Лысов','Валерий','Олегович','5-Б',79879991133),(3,'Самарина','София','Васильевна','7-А',79279991124),(4,'Щербаков','Никита','Алексеевич','8-Б',79879991125),(5,'Шумская','Ангелина','Владиславовна','6-А',79872341124),(6,'Ильясова','Юлия','Ренатовна','5-А',79279991124),(7,'Кацимон','Татьяна','Павловна','6-Б',79871231124),(8,'Бойкова','Кристина','Андреевна','8-А',79379991126),(9,'Аристархова','Наталья','Валерьевна','10-А',79999991127),(10,'Данилова','Диана','Александровна','5-Б',79879991123);
/*!40000 ALTER TABLE `students` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-03 13:15:54
