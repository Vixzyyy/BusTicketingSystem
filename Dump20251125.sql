CREATE DATABASE  IF NOT EXISTS `busticketing` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `busticketing`;
-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: localhost    Database: busticketing
-- ------------------------------------------------------
-- Server version	8.0.40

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
-- Table structure for table `accounts`
--

DROP TABLE IF EXISTS `accounts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `accounts` (
  `user_id` bigint NOT NULL AUTO_INCREMENT,
  `role_id` bigint NOT NULL,
  `user_name` varchar(50) NOT NULL,
  PRIMARY KEY (`user_id`),
  KEY `fk_role_id_idx` (`role_id`),
  CONSTRAINT `fk_role_id` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `accounts`
--

LOCK TABLES `accounts` WRITE;
/*!40000 ALTER TABLE `accounts` DISABLE KEYS */;
INSERT INTO `accounts` VALUES (1,1,'cashier'),(2,2,'admin'),(3,3,'dispatcher');
/*!40000 ALTER TABLE `accounts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `bus_company`
--

DROP TABLE IF EXISTS `bus_company`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bus_company` (
  `company_id` bigint NOT NULL AUTO_INCREMENT,
  `company_name` varchar(255) NOT NULL,
  PRIMARY KEY (`company_id`),
  UNIQUE KEY `company_name_UNIQUE` (`company_name`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `bus_company`
--

LOCK TABLES `bus_company` WRITE;
/*!40000 ALTER TABLE `bus_company` DISABLE KEYS */;
INSERT INTO `bus_company` VALUES (2,'CityLink Bus Co.'),(3,'EasyRide Transport'),(4,'IslaRoad Transport'),(5,'Kumaag Co.'),(1,'SafeTrip Bus Co.');
/*!40000 ALTER TABLE `bus_company` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `bus_types`
--

DROP TABLE IF EXISTS `bus_types`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bus_types` (
  `bus_type_id` bigint NOT NULL AUTO_INCREMENT,
  `class_id` bigint NOT NULL,
  `category_id` bigint NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text,
  `seat_capacity` int NOT NULL,
  PRIMARY KEY (`bus_type_id`),
  KEY `fk_class_id_idx` (`class_id`),
  KEY `fk_category_id_idx` (`category_id`),
  CONSTRAINT `fk_category_id` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_class_id` FOREIGN KEY (`class_id`) REFERENCES `classes` (`class_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `bus_types`
--

LOCK TABLES `bus_types` WRITE;
/*!40000 ALTER TABLE `bus_types` DISABLE KEYS */;
INSERT INTO `bus_types` VALUES (1,1,1,'Regular Mini Bus',NULL,25),(2,2,2,'Deluxe Tour Bus',NULL,45),(3,2,3,'Deluxe Coach',NULL,33),(4,1,3,'Regular Coach',NULL,37),(5,1,2,'Regular Tour Bus',NULL,57),(6,2,1,'Deluxe Mini Bus',NULL,21);
/*!40000 ALTER TABLE `bus_types` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `buses`
--

DROP TABLE IF EXISTS `buses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `buses` (
  `bus_id` bigint NOT NULL AUTO_INCREMENT,
  `bus_type_id` bigint NOT NULL,
  `company_id` bigint NOT NULL,
  `plate_no` varchar(50) NOT NULL,
  `bus_status` enum('MAINTENANCE','AVAILABLE') DEFAULT 'AVAILABLE',
  PRIMARY KEY (`bus_id`),
  UNIQUE KEY `plate_no_UNIQUE` (`plate_no`),
  KEY `fk_bus_type_id_idx` (`bus_type_id`),
  CONSTRAINT `fk_bus_type_id` FOREIGN KEY (`bus_type_id`) REFERENCES `bus_types` (`bus_type_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `buses`
--

LOCK TABLES `buses` WRITE;
/*!40000 ALTER TABLE `buses` DISABLE KEYS */;
INSERT INTO `buses` VALUES (1,1,1,'XYV-234','AVAILABLE'),(2,2,2,'ABC-456','AVAILABLE'),(3,3,3,'CDB-678','AVAILABLE'),(4,4,4,'AWS-890','AVAILABLE'),(5,5,2,'AWS-897','AVAILABLE'),(8,1,2,'XYZ-213','AVAILABLE'),(10,1,1,'ADS-123','AVAILABLE'),(12,1,1,'1116-5568','AVAILABLE'),(13,4,4,'PLA-192','AVAILABLE'),(14,1,2,'AB-7w8','AVAILABLE');
/*!40000 ALTER TABLE `buses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `category_id` bigint NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `description` text,
  PRIMARY KEY (`category_id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'Mini','Smaller bus with limited seating'),(2,'Tour','Large bus designed for long-distance or tourist travel'),(3,'Coach','Standard highway bus');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `classes`
--

DROP TABLE IF EXISTS `classes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `classes` (
  `class_id` bigint NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `description` text,
  PRIMARY KEY (`class_id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `classes`
--

LOCK TABLES `classes` WRITE;
/*!40000 ALTER TABLE `classes` DISABLE KEYS */;
INSERT INTO `classes` VALUES (1,'Regular','Non-airconditioned with limited comfort.'),(2,'Deluxe','Air-conditioned seating with more comfort.');
/*!40000 ALTER TABLE `classes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `employee_accounts`
--

DROP TABLE IF EXISTS `employee_accounts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employee_accounts` (
  `emp_account_id` bigint NOT NULL AUTO_INCREMENT,
  `user_id` bigint NOT NULL,
  `employee_id` bigint NOT NULL,
  `password` varchar(45) NOT NULL DEFAULT '12345',
  `is_active` tinyint NOT NULL DEFAULT '1',
  PRIMARY KEY (`emp_account_id`),
  KEY `fk_user_id_idx` (`user_id`),
  KEY `fk_employee_id_idx` (`employee_id`),
  CONSTRAINT `fk_employee_id` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_user_id` FOREIGN KEY (`user_id`) REFERENCES `accounts` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `employee_accounts`
--

LOCK TABLES `employee_accounts` WRITE;
/*!40000 ALTER TABLE `employee_accounts` DISABLE KEYS */;
INSERT INTO `employee_accounts` VALUES (1,1,106,'12345',1),(2,2,107,'12345',1),(3,3,108,'12132',1);
/*!40000 ALTER TABLE `employee_accounts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `employees`
--

DROP TABLE IF EXISTS `employees`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employees` (
  `employee_id` bigint NOT NULL AUTO_INCREMENT,
  `position` varchar(50) NOT NULL,
  `first_name` varchar(100) NOT NULL,
  `middle_name` varchar(100) DEFAULT NULL,
  `last_name` varchar(100) NOT NULL,
  `contact_no` varchar(20) NOT NULL,
  `email` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`employee_id`)
) ENGINE=InnoDB AUTO_INCREMENT=109 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `employees`
--

LOCK TABLES `employees` WRITE;
/*!40000 ALTER TABLE `employees` DISABLE KEYS */;
INSERT INTO `employees` VALUES (101,'Driver','Driver1',NULL,'Driver1','0992372',NULL),(102,'Driver','Driver2',NULL,'Driver2','0957218',NULL),(103,'Driver','Driver3',NULL,'Driver2','0923423',NULL),(104,'Driver','Driver4',NULL,'Driver4','0927238',NULL),(105,'Driver','Driver5',NULL,'Driver5','097283',NULL),(106,'cashier','ertb',NULL,'ergeg','098',NULL),(107,'admin','admin',NULL,'asda','876865',NULL),(108,'dispatcher','sqf',NULL,'qwf','09787',NULL);
/*!40000 ALTER TABLE `employees` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `fares`
--

DROP TABLE IF EXISTS `fares`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `fares` (
  `fare_id` bigint NOT NULL AUTO_INCREMENT,
  `route_id` bigint NOT NULL,
  `class_id` bigint NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  PRIMARY KEY (`fare_id`),
  KEY `fk_fare_route_id_idx` (`route_id`),
  KEY `fk_fare_class_id_idx` (`class_id`),
  CONSTRAINT `fk_fare_class_id` FOREIGN KEY (`class_id`) REFERENCES `classes` (`class_id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_fare_route_id` FOREIGN KEY (`route_id`) REFERENCES `routes` (`route_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `fares`
--

LOCK TABLES `fares` WRITE;
/*!40000 ALTER TABLE `fares` DISABLE KEYS */;
INSERT INTO `fares` VALUES (1,101,1,199.00),(2,101,2,299.00);
/*!40000 ALTER TABLE `fares` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `payments`
--

DROP TABLE IF EXISTS `payments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payments` (
  `payment_id` bigint NOT NULL AUTO_INCREMENT,
  `reservation_id` bigint NOT NULL,
  `payment_date` date NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  PRIMARY KEY (`payment_id`),
  KEY `fk_payment_reservation_id_idx` (`reservation_id`),
  CONSTRAINT `fk_payment_reservation_id` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `payments`
--

LOCK TABLES `payments` WRITE;
/*!40000 ALTER TABLE `payments` DISABLE KEYS */;
INSERT INTO `payments` VALUES (1,54,'2025-11-16',0.00),(2,53,'2025-11-16',189.00),(3,59,'2025-11-16',491.40),(4,53,'2025-11-16',189.00),(5,59,'2025-11-18',567.00),(6,61,'2025-11-18',123.20),(7,62,'2025-11-19',0.00),(8,63,'2025-11-20',349.50),(9,70,'2025-11-21',154.00),(10,71,'2025-11-21',300.00),(11,73,'2025-11-21',6900.00),(12,74,'2025-11-22',1500.00);
/*!40000 ALTER TABLE `payments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `refunds`
--

DROP TABLE IF EXISTS `refunds`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `refunds` (
  `refund_id` bigint NOT NULL AUTO_INCREMENT,
  `reservation_id` bigint NOT NULL,
  `remarks` varchar(250) DEFAULT NULL,
  `amount` decimal(10,2) NOT NULL,
  PRIMARY KEY (`refund_id`),
  KEY `fk_refund_reservation_id_idx` (`reservation_id`),
  CONSTRAINT `fk_refund_reservation_id` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `refunds`
--

LOCK TABLES `refunds` WRITE;
/*!40000 ALTER TABLE `refunds` DISABLE KEYS */;
INSERT INTO `refunds` VALUES (1,54,'Cancelled by the company',302.40),(2,62,'More than 48 hours before departure',652.40),(3,63,'12 to 48 hours before departure',349.50);
/*!40000 ALTER TABLE `refunds` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `reservation_passengers`
--

DROP TABLE IF EXISTS `reservation_passengers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `reservation_passengers` (
  `res_passenger_id` bigint NOT NULL AUTO_INCREMENT,
  `reservation_id` bigint NOT NULL,
  `seat_name` varchar(200) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `type` enum('Regular','Student','PWD','Senior Citizen') DEFAULT NULL,
  PRIMARY KEY (`res_passenger_id`),
  KEY `fk_reservation_id_idx` (`reservation_id`),
  KEY `fk_trip_seat_id_idx` (`seat_name`),
  CONSTRAINT `fk_reservation_id` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=59 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `reservation_passengers`
--

LOCK TABLES `reservation_passengers` WRITE;
/*!40000 ALTER TABLE `reservation_passengers` DISABLE KEYS */;
INSERT INTO `reservation_passengers` VALUES (1,41,'2D','resf',NULL),(2,42,'2D','saf',NULL),(3,42,'2C','fsf',NULL),(4,43,'3D','cxzc',NULL),(5,43,'3C','ac',NULL),(6,44,'5D','sc',NULL),(7,45,'3D','uhh',NULL),(8,46,'1C','sf',NULL),(9,46,'1A','dsfsa',NULL),(10,47,'5D','we',NULL),(11,48,'4C','ashdjna',NULL),(12,49,'6C','KJXND',NULL),(13,49,'6D','SXAKSCASMF',NULL),(14,50,'4D','renjjrr',NULL),(15,51,'5C','reg','Regular'),(16,52,'6D','ewdf','Regular'),(17,53,'3C','sdv','Regular'),(18,54,'2B','ad','Student'),(19,54,'3B','ddw','PWD'),(20,55,'6C','ako','Regular'),(21,56,'1D','hjshs',NULL),(22,57,'4B','Rafael',NULL),(23,58,'6A','akak','PWD'),(24,59,'2A','Rafae','Regular'),(25,59,'3A','eafar','Regular'),(26,59,'4A','abba','Regular'),(27,60,'1C','abab','Regular'),(28,61,'2D','hannah','Senior Citizen'),(29,61,'2C','uwu','Student'),(30,62,'1D','Raeada','Regular'),(31,62,'1C','sdsds','Regular'),(32,62,'2D','sfsdfwf','Regular'),(33,63,'2D','radgv','Regular'),(34,63,'3D','adan','Regular'),(35,63,'4D','ajdnas','Regular'),(36,64,'3C','sestoso','Regular'),(37,64,'3D','sestos','Regular'),(38,65,'3C','sestoso','Regular'),(39,65,'3D','sestoso','Regular'),(40,66,'3C','s','Regular'),(41,66,'3D','fsf','Regular'),(42,67,'3C','ssafaf','Regular'),(43,67,'3D','asfv','Regular'),(44,68,'3C','sadqd','Regular'),(45,68,'3D','dad','Regular'),(46,69,'1D','AS','Regular'),(47,69,'1C','DS','Regular'),(48,70,'3C','ababa','Regular'),(49,70,'3D','abaa','Regular'),(50,71,'3D','uajnd','Regular'),(51,71,'4D','habch','Regular'),(52,72,'2A','bygvbg','Student'),(53,73,'3C','mama','Senior Citizen'),(54,73,'4C','papa','Senior Citizen'),(55,73,'4D','kuya','Regular'),(56,73,'5C','ate','Regular'),(57,73,'5D','bunso','Regular'),(58,74,'3D','qd','Regular');
/*!40000 ALTER TABLE `reservation_passengers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `reservations`
--

DROP TABLE IF EXISTS `reservations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `reservations` (
  `reservation_id` bigint NOT NULL AUTO_INCREMENT,
  `trip_id` bigint NOT NULL,
  `contact_name` varchar(200) NOT NULL,
  `contact_email` varchar(150) DEFAULT NULL,
  `contact_phone` varchar(50) NOT NULL,
  `status` enum('PENDING','PAID','CANCELLED','RESCHEDULED') NOT NULL DEFAULT 'PENDING',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `created_by` enum('KIOSK','STAFF') NOT NULL DEFAULT 'KIOSK',
  `update_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`reservation_id`),
  KEY `fk_trip_res_idx` (`trip_id`),
  CONSTRAINT `fk_trip_id` FOREIGN KEY (`trip_id`) REFERENCES `trips` (`trip_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=75 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `reservations`
--

LOCK TABLES `reservations` WRITE;
/*!40000 ALTER TABLE `reservations` DISABLE KEYS */;
INSERT INTO `reservations` VALUES (41,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-11 20:27:01','KIOSK','2025-11-20 04:25:00'),(42,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-11 20:28:00','KIOSK','2025-11-20 04:25:00'),(43,5,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-11 20:29:31','KIOSK','2025-11-20 04:25:00'),(44,5,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-11 20:30:29','KIOSK','2025-11-20 04:25:00'),(45,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-12 06:12:02','KIOSK','2025-11-20 04:25:00'),(46,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-12 06:20:53','KIOSK','2025-11-20 04:25:00'),(47,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-12 06:31:59','KIOSK','2025-11-20 04:25:00'),(48,6,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-12 06:43:25','KIOSK','2025-11-20 04:25:00'),(49,6,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-12 11:15:29','KIOSK','2025-11-20 04:25:00'),(50,4,'asds','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-13 02:56:13','KIOSK','2025-11-20 04:25:00'),(51,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-13 06:19:53','KIOSK','2025-11-20 04:25:00'),(52,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-13 06:21:03','KIOSK','2025-11-20 04:25:00'),(53,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','PAID','2025-11-13 06:26:06','KIOSK','2025-11-15 17:56:05'),(54,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-13 07:40:59','KIOSK','2025-11-18 09:40:22'),(55,5,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-13 12:01:42','KIOSK','2025-11-20 04:25:00'),(56,4,'dcz','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-15 11:05:43','KIOSK','2025-11-20 04:25:00'),(57,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-15 13:27:20','KIOSK','2025-11-20 04:25:00'),(58,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-15 15:29:39','KIOSK','2025-11-20 04:25:00'),(59,4,'Kim Jennie','jennierubyjane@gmail.com','09310442399','PAID','2025-11-15 17:58:15','KIOSK','2025-11-15 17:59:33'),(60,5,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-18 04:00:22','KIOSK','2025-11-20 04:25:00'),(61,10,'hannah uwu','jennierubyjane@gmail.com','09310442399','PAID','2025-11-18 04:09:38','KIOSK','2025-11-18 04:11:21'),(62,8,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-18 20:07:38','KIOSK','2025-11-18 20:24:24'),(63,8,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-19 19:13:09','KIOSK','2025-11-20 04:25:00'),(64,10,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-20 04:33:59','KIOSK','2025-11-20 04:37:44'),(65,10,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-20 04:44:11','KIOSK','2025-11-20 04:47:29'),(66,10,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-20 04:53:06','KIOSK','2025-11-20 04:56:53'),(67,10,'Kim Jennie','jennierubyjane@gmail.com','09310442399','CANCELLED','2025-11-20 05:02:08','KIOSK','2025-11-20 05:05:54'),(68,10,'Rafael','ababa@gmail.com','09310442399','CANCELLED','2025-11-20 18:26:19','KIOSK','2025-11-20 18:29:30'),(69,4,'sda','adA@gmail.com','09310442399','CANCELLED','2025-11-21 01:02:33','KIOSK','2025-11-21 01:06:30'),(70,10,'Rafa','ababa@gmail.com','09310442399','PAID','2025-11-21 01:07:02','KIOSK','2025-11-21 01:08:12'),(71,14,'Rafal','abbaab@gmail.com','09310442399','PAID','2025-11-21 05:37:51','KIOSK','2025-11-21 05:40:42'),(72,10,'poiuytre','','09310442399','CANCELLED','2025-11-21 06:12:20','KIOSK','2025-11-21 06:38:16'),(73,18,'Rafael','','09310442399','PAID','2025-11-21 08:27:03','KIOSK','2025-11-21 08:29:40'),(74,18,'rsf','','09310442399','PAID','2025-11-22 09:38:32','KIOSK','2025-11-22 09:39:44');
/*!40000 ALTER TABLE `reservations` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `role_id` bigint NOT NULL AUTO_INCREMENT,
  `role_name` varchar(100) NOT NULL,
  `description` varchar(250) DEFAULT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `ix_role_name` (`role_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'cashier','wdwdc'),(2,'admin','asf'),(3,'Dispatcher','dgeg');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `routes`
--

DROP TABLE IF EXISTS `routes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `routes` (
  `route_id` bigint NOT NULL AUTO_INCREMENT,
  `origin` varchar(200) NOT NULL,
  `destination` varchar(200) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `travel_time` int DEFAULT NULL,
  PRIMARY KEY (`route_id`)
) ENGINE=InnoDB AUTO_INCREMENT=111 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `routes`
--

LOCK TABLES `routes` WRITE;
/*!40000 ALTER TABLE `routes` DISABLE KEYS */;
INSERT INTO `routes` VALUES (101,'Davao','Digos',1,'2025-09-06 09:00:11','2025-11-11 10:03:31',140),(102,'Davao','Mati',1,'2025-09-11 13:10:24','2025-11-11 10:03:31',130),(103,'Davao','Panabo',1,'2025-11-11 08:31:00','2025-11-11 10:03:31',120),(104,'Davao','Tagum',1,'2025-11-11 08:31:00','2025-11-11 10:03:31',83),(105,'Davao','GenSan',1,'2025-11-11 08:31:00','2025-11-11 10:03:31',67),(106,'Davao','Cagayan',1,'2025-11-11 08:31:00','2025-11-11 10:03:31',90),(107,'Davao','Manila',1,'2025-11-17 06:20:23','2025-11-17 06:20:23',400),(108,'Davao','Santa Cruz',1,'2025-11-17 06:42:29','2025-11-17 06:42:29',150),(109,'Davao','Kidapawan',0,'2025-11-18 04:13:50','2025-11-20 20:19:14',180),(110,'DAVAO','COTABATO',1,'2025-11-21 08:10:15','2025-11-21 08:10:15',360);
/*!40000 ALTER TABLE `routes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `seats`
--

DROP TABLE IF EXISTS `seats`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `seats` (
  `seat_id` bigint NOT NULL AUTO_INCREMENT,
  `bus_type_id` bigint NOT NULL,
  `seat_no` varchar(5) NOT NULL,
  PRIMARY KEY (`seat_id`),
  KEY `fk_bus_id_idx` (`bus_type_id`),
  CONSTRAINT `fk_bus_id` FOREIGN KEY (`bus_type_id`) REFERENCES `bus_types` (`bus_type_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=198 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `seats`
--

LOCK TABLES `seats` WRITE;
/*!40000 ALTER TABLE `seats` DISABLE KEYS */;
INSERT INTO `seats` VALUES (1,1,'1A'),(2,1,'1B'),(3,1,'1C'),(4,1,'1D'),(5,1,'2A'),(6,1,'2B'),(7,1,'2C'),(8,1,'2D'),(9,1,'3A'),(10,1,'3B'),(11,1,'3C'),(12,1,'3D'),(13,1,'4A'),(14,1,'4B'),(15,1,'4C'),(16,1,'4D'),(17,1,'5A'),(18,1,'5B'),(19,1,'5C'),(20,1,'5D'),(21,1,'6A'),(22,1,'6B'),(23,1,'6C'),(24,1,'6D'),(25,1,'6M'),(26,2,'1A'),(27,2,'1B'),(28,2,'1C'),(29,2,'1D'),(30,2,'2A'),(31,2,'2B'),(32,2,'2C'),(33,2,'2D'),(34,2,'3A'),(35,2,'3B'),(36,2,'3C'),(37,2,'3D'),(38,2,'4A'),(39,2,'4B'),(40,2,'4C'),(41,2,'4D'),(42,2,'5A'),(43,2,'5B'),(44,2,'5C'),(45,2,'5D'),(46,2,'6A'),(47,2,'6B'),(48,2,'6C'),(49,2,'6D'),(50,2,'7A'),(51,2,'7B'),(52,2,'7C'),(53,2,'7D'),(54,2,'8A'),(55,2,'8B'),(56,2,'8C'),(57,2,'8D'),(58,2,'9A'),(59,2,'9B'),(60,2,'9C'),(61,2,'9D'),(62,2,'10A'),(63,2,'10B'),(64,2,'10C'),(65,2,'10D'),(66,2,'11A'),(67,2,'11B'),(68,2,'11C'),(69,2,'11D'),(70,2,'11M'),(71,3,'1A'),(72,3,'1B'),(73,3,'1C'),(74,3,'1D'),(75,3,'2A'),(76,3,'2B'),(77,3,'2C'),(78,3,'2D'),(79,3,'3A'),(80,3,'3B'),(81,3,'3C'),(82,3,'3D'),(83,3,'4A'),(84,3,'4B'),(85,3,'4C'),(86,3,'4D'),(87,3,'5A'),(88,3,'5B'),(89,3,'5C'),(90,3,'5D'),(91,3,'6A'),(92,3,'6B'),(93,3,'6C'),(94,3,'6D'),(95,3,'7A'),(96,3,'7B'),(97,3,'7C'),(98,3,'7D'),(99,3,'8A'),(100,3,'8B'),(101,3,'8C'),(102,3,'8D'),(103,3,'8M'),(104,4,'1A'),(105,4,'1B'),(106,4,'1C'),(107,4,'1D'),(108,4,'2A'),(109,4,'2B'),(110,4,'2C'),(111,4,'2D'),(112,4,'3A'),(113,4,'3B'),(114,4,'3C'),(115,4,'3D'),(116,4,'4A'),(117,4,'4B'),(118,4,'4'),(119,4,'4D'),(120,4,'5A'),(121,4,'5B'),(122,4,'5C'),(123,4,'5D'),(124,4,'6A'),(125,4,'6B'),(126,4,'6C'),(127,4,'6D'),(128,4,'7A'),(129,4,'7B'),(130,4,'7C'),(131,4,'7D'),(132,4,'8A'),(133,4,'8B'),(134,4,'8C'),(135,4,'8D'),(136,4,'9A'),(137,4,'9B'),(138,4,'9C'),(139,4,'9D'),(140,4,'9M'),(141,5,'1A'),(142,5,'1B'),(143,5,'1C'),(144,5,'1D'),(145,5,'2A'),(146,5,'2B'),(147,5,'2C'),(148,5,'2D'),(149,5,'3A'),(150,5,'3B'),(151,5,'3C'),(152,5,'3D'),(153,5,'4A'),(154,5,'4B'),(155,5,'4C'),(156,5,'4D'),(157,5,'5A'),(158,5,'5B'),(159,5,'5C'),(160,5,'5D'),(161,5,'6A'),(162,5,'6B'),(163,5,'6C'),(164,5,'6D'),(165,5,'7A'),(166,5,'7B'),(167,5,'7C'),(168,5,'7D'),(169,5,'8A'),(170,5,'8B'),(171,5,'8C'),(172,5,'8D'),(173,5,'9A'),(174,5,'9B'),(175,5,'9C'),(176,5,'9D'),(177,5,'10A'),(178,5,'10B'),(179,5,'10C'),(180,5,'10D'),(181,5,'11A'),(182,5,'11B'),(183,5,'11C'),(184,5,'11D'),(185,5,'12A'),(186,5,'12B'),(187,5,'12C'),(188,5,'12D'),(189,5,'13A'),(190,5,'13B'),(191,5,'13C'),(192,5,'13D'),(193,5,'14A'),(194,5,'14B'),(195,5,'14C'),(196,5,'14D'),(197,5,'14M');
/*!40000 ALTER TABLE `seats` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `staffs`
--

DROP TABLE IF EXISTS `staffs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `staffs` (
  `staff_id` bigint NOT NULL AUTO_INCREMENT,
  `role` enum('CASHIER','ADMIN') NOT NULL,
  `first_name` varchar(255) NOT NULL,
  `last_name` varchar(255) NOT NULL,
  `user_name` varchar(50) NOT NULL,
  `password` varchar(50) NOT NULL,
  PRIMARY KEY (`staff_id`),
  UNIQUE KEY `user_name_UNIQUE` (`user_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `staffs`
--

LOCK TABLES `staffs` WRITE;
/*!40000 ALTER TABLE `staffs` DISABLE KEYS */;
INSERT INTO `staffs` VALUES (1,'ADMIN','Rafael','Ababa','admin','12345'),(2,'CASHIER','Ababa','Rafael','cashier','12345'),(3,'CASHIER','abs','sas','cashier1','12345');
/*!40000 ALTER TABLE `staffs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `terminal_pairs`
--

DROP TABLE IF EXISTS `terminal_pairs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `terminal_pairs` (
  `from_terminal_id` bigint NOT NULL,
  `to_terminal_id` bigint NOT NULL,
  `travel_time` bigint DEFAULT NULL,
  PRIMARY KEY (`from_terminal_id`,`to_terminal_id`),
  KEY `to_terminal_id` (`to_terminal_id`),
  CONSTRAINT `terminal_pairs_ibfk_1` FOREIGN KEY (`from_terminal_id`) REFERENCES `terminals` (`terminal_id`),
  CONSTRAINT `terminal_pairs_ibfk_2` FOREIGN KEY (`to_terminal_id`) REFERENCES `terminals` (`terminal_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `terminal_pairs`
--

LOCK TABLES `terminal_pairs` WRITE;
/*!40000 ALTER TABLE `terminal_pairs` DISABLE KEYS */;
INSERT INTO `terminal_pairs` VALUES (1,2,20),(1,3,30),(1,4,NULL),(2,1,25),(2,3,30),(2,4,NULL),(3,1,32),(3,2,28),(3,4,NULL),(4,1,NULL),(4,2,NULL),(4,3,NULL);
/*!40000 ALTER TABLE `terminal_pairs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `terminals`
--

DROP TABLE IF EXISTS `terminals`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `terminals` (
  `terminal_id` bigint NOT NULL AUTO_INCREMENT,
  `name` varchar(150) NOT NULL,
  `address` text,
  `city` varchar(100) NOT NULL,
  `province` varchar(100) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`terminal_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `terminals`
--

LOCK TABLES `terminals` WRITE;
/*!40000 ALTER TABLE `terminals` DISABLE KEYS */;
INSERT INTO `terminals` VALUES (1,'Davao','a,a,a','A','A','2025-09-06 09:01:45','2025-10-08 16:34:07'),(2,'Digos','b,b,b','B','B','2025-09-06 09:02:22','2025-10-08 16:34:07'),(3,'Panabo','c,c,c','C','C','2025-09-06 09:02:46','2025-10-08 16:34:07'),(4,'Tagum','d,d,d','D','D','2025-09-13 05:39:18','2025-10-08 16:34:07');
/*!40000 ALTER TABLE `terminals` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `terminals_AFTER_INSERT` AFTER INSERT ON `terminals` FOR EACH ROW BEGIN
	CALL GenerateTerminalPairs();
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `trip_seats`
--

DROP TABLE IF EXISTS `trip_seats`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `trip_seats` (
  `trip_seat_id` bigint NOT NULL AUTO_INCREMENT,
  `trip_id` bigint NOT NULL,
  `seat_id` bigint NOT NULL,
  `status` enum('AVAILABLE','RESERVED') NOT NULL DEFAULT 'AVAILABLE',
  PRIMARY KEY (`trip_seat_id`),
  KEY `fk_seat_id_idx` (`seat_id`),
  KEY `fk_seat_trip_idx` (`trip_id`),
  CONSTRAINT `fk_seat_id` FOREIGN KEY (`seat_id`) REFERENCES `seats` (`seat_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=1864 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `trip_seats`
--

LOCK TABLES `trip_seats` WRITE;
/*!40000 ALTER TABLE `trip_seats` DISABLE KEYS */;
INSERT INTO `trip_seats` VALUES (1107,2,1,'AVAILABLE'),(1108,2,2,'AVAILABLE'),(1109,2,3,'AVAILABLE'),(1110,2,4,'AVAILABLE'),(1111,2,5,'AVAILABLE'),(1112,2,6,'AVAILABLE'),(1113,2,7,'AVAILABLE'),(1114,2,8,'AVAILABLE'),(1115,2,9,'AVAILABLE'),(1116,2,10,'AVAILABLE'),(1117,2,11,'AVAILABLE'),(1118,2,12,'AVAILABLE'),(1119,2,13,'AVAILABLE'),(1120,2,14,'AVAILABLE'),(1121,2,15,'AVAILABLE'),(1122,2,16,'AVAILABLE'),(1123,2,17,'AVAILABLE'),(1124,2,18,'AVAILABLE'),(1125,2,19,'AVAILABLE'),(1126,2,20,'AVAILABLE'),(1127,2,21,'AVAILABLE'),(1128,2,22,'AVAILABLE'),(1129,2,23,'AVAILABLE'),(1130,2,24,'AVAILABLE'),(1131,2,25,'AVAILABLE'),(1138,3,1,'AVAILABLE'),(1139,3,2,'AVAILABLE'),(1140,3,3,'AVAILABLE'),(1141,3,4,'AVAILABLE'),(1142,3,5,'AVAILABLE'),(1143,3,6,'AVAILABLE'),(1144,3,7,'AVAILABLE'),(1145,3,8,'AVAILABLE'),(1146,3,9,'AVAILABLE'),(1147,3,10,'AVAILABLE'),(1148,3,11,'AVAILABLE'),(1149,3,12,'AVAILABLE'),(1150,3,13,'AVAILABLE'),(1151,3,14,'AVAILABLE'),(1152,3,15,'AVAILABLE'),(1153,3,16,'AVAILABLE'),(1154,3,17,'AVAILABLE'),(1155,3,18,'AVAILABLE'),(1156,3,19,'AVAILABLE'),(1157,3,20,'AVAILABLE'),(1158,3,21,'AVAILABLE'),(1159,3,22,'AVAILABLE'),(1160,3,23,'AVAILABLE'),(1161,3,24,'AVAILABLE'),(1162,3,25,'AVAILABLE'),(1169,4,1,'AVAILABLE'),(1170,4,2,'AVAILABLE'),(1171,4,3,'AVAILABLE'),(1172,4,4,'AVAILABLE'),(1173,4,5,'RESERVED'),(1174,4,6,'AVAILABLE'),(1175,4,7,'AVAILABLE'),(1176,4,8,'AVAILABLE'),(1177,4,9,'RESERVED'),(1178,4,10,'AVAILABLE'),(1179,4,11,'RESERVED'),(1180,4,12,'AVAILABLE'),(1181,4,13,'RESERVED'),(1182,4,14,'AVAILABLE'),(1183,4,15,'AVAILABLE'),(1184,4,16,'AVAILABLE'),(1185,4,17,'AVAILABLE'),(1186,4,18,'AVAILABLE'),(1187,4,19,'AVAILABLE'),(1188,4,20,'AVAILABLE'),(1189,4,21,'AVAILABLE'),(1190,4,22,'AVAILABLE'),(1191,4,23,'AVAILABLE'),(1192,4,24,'AVAILABLE'),(1193,4,25,'AVAILABLE'),(1200,5,26,'AVAILABLE'),(1201,5,27,'AVAILABLE'),(1202,5,28,'AVAILABLE'),(1203,5,29,'AVAILABLE'),(1204,5,30,'AVAILABLE'),(1205,5,31,'AVAILABLE'),(1206,5,32,'AVAILABLE'),(1207,5,33,'AVAILABLE'),(1208,5,34,'AVAILABLE'),(1209,5,35,'AVAILABLE'),(1210,5,36,'AVAILABLE'),(1211,5,37,'AVAILABLE'),(1212,5,38,'AVAILABLE'),(1213,5,39,'AVAILABLE'),(1214,5,40,'AVAILABLE'),(1215,5,41,'AVAILABLE'),(1216,5,42,'AVAILABLE'),(1217,5,43,'AVAILABLE'),(1218,5,44,'AVAILABLE'),(1219,5,45,'AVAILABLE'),(1220,5,46,'AVAILABLE'),(1221,5,47,'AVAILABLE'),(1222,5,48,'AVAILABLE'),(1223,5,49,'AVAILABLE'),(1224,5,50,'AVAILABLE'),(1225,5,51,'AVAILABLE'),(1226,5,52,'AVAILABLE'),(1227,5,53,'AVAILABLE'),(1228,5,54,'AVAILABLE'),(1229,5,55,'AVAILABLE'),(1230,5,56,'AVAILABLE'),(1231,5,57,'AVAILABLE'),(1232,5,58,'AVAILABLE'),(1233,5,59,'AVAILABLE'),(1234,5,60,'AVAILABLE'),(1235,5,61,'AVAILABLE'),(1236,5,62,'AVAILABLE'),(1237,5,63,'AVAILABLE'),(1238,5,64,'AVAILABLE'),(1239,5,65,'AVAILABLE'),(1240,5,66,'AVAILABLE'),(1241,5,67,'AVAILABLE'),(1242,5,68,'AVAILABLE'),(1243,5,69,'AVAILABLE'),(1244,5,70,'AVAILABLE'),(1263,6,71,'AVAILABLE'),(1264,6,72,'AVAILABLE'),(1265,6,73,'AVAILABLE'),(1266,6,74,'AVAILABLE'),(1267,6,75,'AVAILABLE'),(1268,6,76,'AVAILABLE'),(1269,6,77,'AVAILABLE'),(1270,6,78,'AVAILABLE'),(1271,6,79,'AVAILABLE'),(1272,6,80,'AVAILABLE'),(1273,6,81,'AVAILABLE'),(1274,6,82,'AVAILABLE'),(1275,6,83,'AVAILABLE'),(1276,6,84,'AVAILABLE'),(1277,6,85,'AVAILABLE'),(1278,6,86,'AVAILABLE'),(1279,6,87,'AVAILABLE'),(1280,6,88,'AVAILABLE'),(1281,6,89,'AVAILABLE'),(1282,6,90,'AVAILABLE'),(1283,6,91,'AVAILABLE'),(1284,6,92,'AVAILABLE'),(1285,6,93,'AVAILABLE'),(1286,6,94,'AVAILABLE'),(1287,6,95,'AVAILABLE'),(1288,6,96,'AVAILABLE'),(1289,6,97,'AVAILABLE'),(1290,6,98,'AVAILABLE'),(1291,6,99,'AVAILABLE'),(1292,6,100,'AVAILABLE'),(1293,6,101,'AVAILABLE'),(1294,6,102,'AVAILABLE'),(1295,6,103,'AVAILABLE'),(1326,7,104,'AVAILABLE'),(1327,7,105,'AVAILABLE'),(1328,7,106,'AVAILABLE'),(1329,7,107,'AVAILABLE'),(1330,7,108,'AVAILABLE'),(1331,7,109,'AVAILABLE'),(1332,7,110,'AVAILABLE'),(1333,7,111,'AVAILABLE'),(1334,7,112,'AVAILABLE'),(1335,7,113,'AVAILABLE'),(1336,7,114,'AVAILABLE'),(1337,7,115,'AVAILABLE'),(1338,7,116,'AVAILABLE'),(1339,7,117,'AVAILABLE'),(1340,7,118,'AVAILABLE'),(1341,7,119,'AVAILABLE'),(1342,7,120,'AVAILABLE'),(1343,7,121,'AVAILABLE'),(1344,7,122,'AVAILABLE'),(1345,7,123,'AVAILABLE'),(1346,7,124,'AVAILABLE'),(1347,7,125,'AVAILABLE'),(1348,7,126,'AVAILABLE'),(1349,7,127,'AVAILABLE'),(1350,7,128,'AVAILABLE'),(1351,7,129,'AVAILABLE'),(1352,7,130,'AVAILABLE'),(1353,7,131,'AVAILABLE'),(1354,7,132,'AVAILABLE'),(1355,7,133,'AVAILABLE'),(1356,7,134,'AVAILABLE'),(1357,7,135,'AVAILABLE'),(1358,7,136,'AVAILABLE'),(1359,7,137,'AVAILABLE'),(1360,7,138,'AVAILABLE'),(1361,7,139,'AVAILABLE'),(1362,7,140,'AVAILABLE'),(1389,8,1,'AVAILABLE'),(1390,8,2,'AVAILABLE'),(1391,8,3,'AVAILABLE'),(1392,8,4,'AVAILABLE'),(1393,8,5,'AVAILABLE'),(1394,8,6,'AVAILABLE'),(1395,8,7,'AVAILABLE'),(1396,8,8,'AVAILABLE'),(1397,8,9,'AVAILABLE'),(1398,8,10,'AVAILABLE'),(1399,8,11,'AVAILABLE'),(1400,8,12,'AVAILABLE'),(1401,8,13,'AVAILABLE'),(1402,8,14,'AVAILABLE'),(1403,8,15,'AVAILABLE'),(1404,8,16,'AVAILABLE'),(1405,8,17,'AVAILABLE'),(1406,8,18,'AVAILABLE'),(1407,8,19,'AVAILABLE'),(1408,8,20,'AVAILABLE'),(1409,8,21,'AVAILABLE'),(1410,8,22,'AVAILABLE'),(1411,8,23,'AVAILABLE'),(1412,8,24,'AVAILABLE'),(1413,8,25,'AVAILABLE'),(1414,9,26,'AVAILABLE'),(1415,9,27,'AVAILABLE'),(1416,9,28,'AVAILABLE'),(1417,9,29,'AVAILABLE'),(1418,9,30,'AVAILABLE'),(1419,9,31,'AVAILABLE'),(1420,9,32,'AVAILABLE'),(1421,9,33,'AVAILABLE'),(1422,9,34,'AVAILABLE'),(1423,9,35,'AVAILABLE'),(1424,9,36,'AVAILABLE'),(1425,9,37,'AVAILABLE'),(1426,9,38,'AVAILABLE'),(1427,9,39,'AVAILABLE'),(1428,9,40,'AVAILABLE'),(1429,9,41,'AVAILABLE'),(1430,9,42,'AVAILABLE'),(1431,9,43,'AVAILABLE'),(1432,9,44,'AVAILABLE'),(1433,9,45,'AVAILABLE'),(1434,9,46,'AVAILABLE'),(1435,9,47,'AVAILABLE'),(1436,9,48,'AVAILABLE'),(1437,9,49,'AVAILABLE'),(1438,9,50,'AVAILABLE'),(1439,9,51,'AVAILABLE'),(1440,9,52,'AVAILABLE'),(1441,9,53,'AVAILABLE'),(1442,9,54,'AVAILABLE'),(1443,9,55,'AVAILABLE'),(1444,9,56,'AVAILABLE'),(1445,9,57,'AVAILABLE'),(1446,9,58,'AVAILABLE'),(1447,9,59,'AVAILABLE'),(1448,9,60,'AVAILABLE'),(1449,9,61,'AVAILABLE'),(1450,9,62,'AVAILABLE'),(1451,9,63,'AVAILABLE'),(1452,9,64,'AVAILABLE'),(1453,9,65,'AVAILABLE'),(1454,9,66,'AVAILABLE'),(1455,9,67,'AVAILABLE'),(1456,9,68,'AVAILABLE'),(1457,9,69,'AVAILABLE'),(1458,9,70,'AVAILABLE'),(1477,10,1,'AVAILABLE'),(1478,10,2,'AVAILABLE'),(1479,10,3,'AVAILABLE'),(1480,10,4,'AVAILABLE'),(1481,10,5,'AVAILABLE'),(1482,10,6,'AVAILABLE'),(1483,10,7,'RESERVED'),(1484,10,8,'RESERVED'),(1485,10,9,'AVAILABLE'),(1486,10,10,'AVAILABLE'),(1487,10,11,'AVAILABLE'),(1488,10,12,'AVAILABLE'),(1489,10,13,'AVAILABLE'),(1490,10,14,'AVAILABLE'),(1491,10,15,'AVAILABLE'),(1492,10,16,'AVAILABLE'),(1493,10,17,'AVAILABLE'),(1494,10,18,'AVAILABLE'),(1495,10,19,'AVAILABLE'),(1496,10,20,'AVAILABLE'),(1497,10,21,'AVAILABLE'),(1498,10,22,'AVAILABLE'),(1499,10,23,'AVAILABLE'),(1500,10,24,'AVAILABLE'),(1501,10,25,'AVAILABLE'),(1508,11,1,'AVAILABLE'),(1509,11,2,'AVAILABLE'),(1510,11,3,'AVAILABLE'),(1511,11,4,'AVAILABLE'),(1512,11,5,'AVAILABLE'),(1513,11,6,'AVAILABLE'),(1514,11,7,'AVAILABLE'),(1515,11,8,'AVAILABLE'),(1516,11,9,'AVAILABLE'),(1517,11,10,'AVAILABLE'),(1518,11,11,'AVAILABLE'),(1519,11,12,'AVAILABLE'),(1520,11,13,'AVAILABLE'),(1521,11,14,'AVAILABLE'),(1522,11,15,'AVAILABLE'),(1523,11,16,'AVAILABLE'),(1524,11,17,'AVAILABLE'),(1525,11,18,'AVAILABLE'),(1526,11,19,'AVAILABLE'),(1527,11,20,'AVAILABLE'),(1528,11,21,'AVAILABLE'),(1529,11,22,'AVAILABLE'),(1530,11,23,'AVAILABLE'),(1531,11,24,'AVAILABLE'),(1532,11,25,'AVAILABLE'),(1539,12,1,'AVAILABLE'),(1540,12,2,'AVAILABLE'),(1541,12,3,'AVAILABLE'),(1542,12,4,'AVAILABLE'),(1543,12,5,'AVAILABLE'),(1544,12,6,'AVAILABLE'),(1545,12,7,'AVAILABLE'),(1546,12,8,'AVAILABLE'),(1547,12,9,'AVAILABLE'),(1548,12,10,'AVAILABLE'),(1549,12,11,'AVAILABLE'),(1550,12,12,'AVAILABLE'),(1551,12,13,'AVAILABLE'),(1552,12,14,'AVAILABLE'),(1553,12,15,'AVAILABLE'),(1554,12,16,'AVAILABLE'),(1555,12,17,'AVAILABLE'),(1556,12,18,'AVAILABLE'),(1557,12,19,'AVAILABLE'),(1558,12,20,'AVAILABLE'),(1559,12,21,'AVAILABLE'),(1560,12,22,'AVAILABLE'),(1561,12,23,'AVAILABLE'),(1562,12,24,'AVAILABLE'),(1563,12,25,'AVAILABLE'),(1564,13,26,'AVAILABLE'),(1565,13,27,'AVAILABLE'),(1566,13,28,'AVAILABLE'),(1567,13,29,'AVAILABLE'),(1568,13,30,'AVAILABLE'),(1569,13,31,'AVAILABLE'),(1570,13,32,'AVAILABLE'),(1571,13,33,'AVAILABLE'),(1572,13,34,'AVAILABLE'),(1573,13,35,'AVAILABLE'),(1574,13,36,'AVAILABLE'),(1575,13,37,'AVAILABLE'),(1576,13,38,'AVAILABLE'),(1577,13,39,'AVAILABLE'),(1578,13,40,'AVAILABLE'),(1579,13,41,'AVAILABLE'),(1580,13,42,'AVAILABLE'),(1581,13,43,'AVAILABLE'),(1582,13,44,'AVAILABLE'),(1583,13,45,'AVAILABLE'),(1584,13,46,'AVAILABLE'),(1585,13,47,'AVAILABLE'),(1586,13,48,'AVAILABLE'),(1587,13,49,'AVAILABLE'),(1588,13,50,'AVAILABLE'),(1589,13,51,'AVAILABLE'),(1590,13,52,'AVAILABLE'),(1591,13,53,'AVAILABLE'),(1592,13,54,'AVAILABLE'),(1593,13,55,'AVAILABLE'),(1594,13,56,'AVAILABLE'),(1595,13,57,'AVAILABLE'),(1596,13,58,'AVAILABLE'),(1597,13,59,'AVAILABLE'),(1598,13,60,'AVAILABLE'),(1599,13,61,'AVAILABLE'),(1600,13,62,'AVAILABLE'),(1601,13,63,'AVAILABLE'),(1602,13,64,'AVAILABLE'),(1603,13,65,'AVAILABLE'),(1604,13,66,'AVAILABLE'),(1605,13,67,'AVAILABLE'),(1606,13,68,'AVAILABLE'),(1607,13,69,'AVAILABLE'),(1608,13,70,'AVAILABLE'),(1627,14,1,'AVAILABLE'),(1628,14,2,'AVAILABLE'),(1629,14,3,'AVAILABLE'),(1630,14,4,'AVAILABLE'),(1631,14,5,'AVAILABLE'),(1632,14,6,'AVAILABLE'),(1633,14,7,'AVAILABLE'),(1634,14,8,'AVAILABLE'),(1635,14,9,'AVAILABLE'),(1636,14,10,'AVAILABLE'),(1637,14,11,'AVAILABLE'),(1638,14,12,'RESERVED'),(1639,14,13,'AVAILABLE'),(1640,14,14,'AVAILABLE'),(1641,14,15,'AVAILABLE'),(1642,14,16,'RESERVED'),(1643,14,17,'AVAILABLE'),(1644,14,18,'AVAILABLE'),(1645,14,19,'AVAILABLE'),(1646,14,20,'AVAILABLE'),(1647,14,21,'AVAILABLE'),(1648,14,22,'AVAILABLE'),(1649,14,23,'AVAILABLE'),(1650,14,24,'AVAILABLE'),(1651,14,25,'AVAILABLE'),(1652,15,71,'AVAILABLE'),(1653,15,72,'AVAILABLE'),(1654,15,73,'AVAILABLE'),(1655,15,74,'AVAILABLE'),(1656,15,75,'AVAILABLE'),(1657,15,76,'AVAILABLE'),(1658,15,77,'AVAILABLE'),(1659,15,78,'AVAILABLE'),(1660,15,79,'AVAILABLE'),(1661,15,80,'AVAILABLE'),(1662,15,81,'AVAILABLE'),(1663,15,82,'AVAILABLE'),(1664,15,83,'AVAILABLE'),(1665,15,84,'AVAILABLE'),(1666,15,85,'AVAILABLE'),(1667,15,86,'AVAILABLE'),(1668,15,87,'AVAILABLE'),(1669,15,88,'AVAILABLE'),(1670,15,89,'AVAILABLE'),(1671,15,90,'AVAILABLE'),(1672,15,91,'AVAILABLE'),(1673,15,92,'AVAILABLE'),(1674,15,93,'AVAILABLE'),(1675,15,94,'AVAILABLE'),(1676,15,95,'AVAILABLE'),(1677,15,96,'AVAILABLE'),(1678,15,97,'AVAILABLE'),(1679,15,98,'AVAILABLE'),(1680,15,99,'AVAILABLE'),(1681,15,100,'AVAILABLE'),(1682,15,101,'AVAILABLE'),(1683,15,102,'AVAILABLE'),(1684,15,103,'AVAILABLE'),(1715,16,1,'AVAILABLE'),(1716,16,2,'AVAILABLE'),(1717,16,3,'AVAILABLE'),(1718,16,4,'AVAILABLE'),(1719,16,5,'AVAILABLE'),(1720,16,6,'AVAILABLE'),(1721,16,7,'AVAILABLE'),(1722,16,8,'AVAILABLE'),(1723,16,9,'AVAILABLE'),(1724,16,10,'AVAILABLE'),(1725,16,11,'AVAILABLE'),(1726,16,12,'AVAILABLE'),(1727,16,13,'AVAILABLE'),(1728,16,14,'AVAILABLE'),(1729,16,15,'AVAILABLE'),(1730,16,16,'AVAILABLE'),(1731,16,17,'AVAILABLE'),(1732,16,18,'AVAILABLE'),(1733,16,19,'AVAILABLE'),(1734,16,20,'AVAILABLE'),(1735,16,21,'AVAILABLE'),(1736,16,22,'AVAILABLE'),(1737,16,23,'AVAILABLE'),(1738,16,24,'AVAILABLE'),(1739,16,25,'AVAILABLE'),(1746,17,1,'AVAILABLE'),(1747,17,2,'AVAILABLE'),(1748,17,3,'AVAILABLE'),(1749,17,4,'AVAILABLE'),(1750,17,5,'AVAILABLE'),(1751,17,6,'AVAILABLE'),(1752,17,7,'AVAILABLE'),(1753,17,8,'AVAILABLE'),(1754,17,9,'AVAILABLE'),(1755,17,10,'AVAILABLE'),(1756,17,11,'AVAILABLE'),(1757,17,12,'AVAILABLE'),(1758,17,13,'AVAILABLE'),(1759,17,14,'AVAILABLE'),(1760,17,15,'AVAILABLE'),(1761,17,16,'AVAILABLE'),(1762,17,17,'AVAILABLE'),(1763,17,18,'AVAILABLE'),(1764,17,19,'AVAILABLE'),(1765,17,20,'AVAILABLE'),(1766,17,21,'AVAILABLE'),(1767,17,22,'AVAILABLE'),(1768,17,23,'AVAILABLE'),(1769,17,24,'AVAILABLE'),(1770,17,25,'AVAILABLE'),(1777,18,1,'AVAILABLE'),(1778,18,2,'AVAILABLE'),(1779,18,3,'AVAILABLE'),(1780,18,4,'AVAILABLE'),(1781,18,5,'AVAILABLE'),(1782,18,6,'AVAILABLE'),(1783,18,7,'AVAILABLE'),(1784,18,8,'AVAILABLE'),(1785,18,9,'AVAILABLE'),(1786,18,10,'AVAILABLE'),(1787,18,11,'RESERVED'),(1788,18,12,'RESERVED'),(1789,18,13,'AVAILABLE'),(1790,18,14,'AVAILABLE'),(1791,18,15,'RESERVED'),(1792,18,16,'RESERVED'),(1793,18,17,'AVAILABLE'),(1794,18,18,'AVAILABLE'),(1795,18,19,'RESERVED'),(1796,18,20,'RESERVED'),(1797,18,21,'AVAILABLE'),(1798,18,22,'AVAILABLE'),(1799,18,23,'AVAILABLE'),(1800,18,24,'AVAILABLE'),(1801,18,25,'AVAILABLE'),(1808,19,1,'AVAILABLE'),(1809,19,2,'AVAILABLE'),(1810,19,3,'AVAILABLE'),(1811,19,4,'AVAILABLE'),(1812,19,5,'AVAILABLE'),(1813,19,6,'AVAILABLE'),(1814,19,7,'AVAILABLE'),(1815,19,8,'AVAILABLE'),(1816,19,9,'AVAILABLE'),(1817,19,10,'AVAILABLE'),(1818,19,11,'AVAILABLE'),(1819,19,12,'AVAILABLE'),(1820,19,13,'AVAILABLE'),(1821,19,14,'AVAILABLE'),(1822,19,15,'AVAILABLE'),(1823,19,16,'AVAILABLE'),(1824,19,17,'AVAILABLE'),(1825,19,18,'AVAILABLE'),(1826,19,19,'AVAILABLE'),(1827,19,20,'AVAILABLE'),(1828,19,21,'AVAILABLE'),(1829,19,22,'AVAILABLE'),(1830,19,23,'AVAILABLE'),(1831,19,24,'AVAILABLE'),(1832,19,25,'AVAILABLE'),(1833,20,1,'AVAILABLE'),(1834,20,2,'AVAILABLE'),(1835,20,3,'AVAILABLE'),(1836,20,4,'AVAILABLE'),(1837,20,5,'AVAILABLE'),(1838,20,6,'AVAILABLE'),(1839,20,7,'AVAILABLE'),(1840,20,8,'AVAILABLE'),(1841,20,9,'AVAILABLE'),(1842,20,10,'AVAILABLE'),(1843,20,11,'AVAILABLE'),(1844,20,12,'AVAILABLE'),(1845,20,13,'AVAILABLE'),(1846,20,14,'AVAILABLE'),(1847,20,15,'AVAILABLE'),(1848,20,16,'AVAILABLE'),(1849,20,17,'AVAILABLE'),(1850,20,18,'AVAILABLE'),(1851,20,19,'AVAILABLE'),(1852,20,20,'AVAILABLE'),(1853,20,21,'AVAILABLE'),(1854,20,22,'AVAILABLE'),(1855,20,23,'AVAILABLE'),(1856,20,24,'AVAILABLE'),(1857,20,25,'AVAILABLE');
/*!40000 ALTER TABLE `trip_seats` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `trips`
--

DROP TABLE IF EXISTS `trips`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `trips` (
  `trip_id` bigint NOT NULL AUTO_INCREMENT,
  `route_id` bigint NOT NULL,
  `bus_id` bigint NOT NULL,
  `trip_date` date NOT NULL,
  `departure_time` time NOT NULL,
  `arrival_time` time DEFAULT NULL,
  `trip_status` enum('SCHEDULED','ON GOING','COMPLETED','CANCELLED','RESCHEDULED') NOT NULL DEFAULT 'SCHEDULED',
  `fare` decimal(10,2) NOT NULL,
  PRIMARY KEY (`trip_id`),
  KEY `fk_bus_id_idx` (`bus_id`),
  KEY `fk_trip_route_id_idx` (`route_id`),
  CONSTRAINT `fk_trip_bus_id` FOREIGN KEY (`bus_id`) REFERENCES `buses` (`bus_id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_trip_route_id` FOREIGN KEY (`route_id`) REFERENCES `routes` (`route_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `trips`
--

LOCK TABLES `trips` WRITE;
/*!40000 ALTER TABLE `trips` DISABLE KEYS */;
INSERT INTO `trips` VALUES (4,101,1,'2025-11-22','08:00:00','10:20:00','RESCHEDULED',189.00),(5,101,2,'2025-09-28','08:00:00','10:20:00','SCHEDULED',152.00),(6,101,3,'2025-09-28','08:00:00','10:20:00','CANCELLED',122.00),(7,101,4,'2025-09-28','08:00:00','10:20:00','SCHEDULED',123.00),(8,101,1,'2025-11-22','08:00:00','10:20:00','SCHEDULED',233.00),(9,101,2,'2025-11-12','10:00:00','12:20:00','SCHEDULED',99.00),(10,101,10,'2025-11-22','06:00:00','08:20:00','SCHEDULED',77.00),(11,101,10,'2025-11-22','10:00:00','12:20:00','SCHEDULED',99.00),(12,101,10,'2025-11-12','10:00:00','12:20:00','SCHEDULED',150.00),(13,109,2,'2025-11-12','06:30:00','09:30:00','SCHEDULED',180.00),(14,101,10,'2025-12-01','10:30:00','12:50:00','SCHEDULED',150.00),(15,105,3,'2025-11-12','09:00:00','10:07:00','SCHEDULED',168.00),(16,101,12,'2025-11-24','08:00:00','10:20:00','SCHEDULED',901.00),(17,101,12,'2025-11-21','18:00:00','20:20:00','SCHEDULED',122.00),(18,110,14,'2025-11-25','08:00:00','14:00:00','SCHEDULED',1500.00),(19,102,14,'2025-11-26','08:00:00','10:10:00','SCHEDULED',800.00),(20,101,12,'2025-11-27','17:30:00','18:30:00','SCHEDULED',232.00);
/*!40000 ALTER TABLE `trips` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'busticketing'
--
/*!50106 SET @save_time_zone= @@TIME_ZONE */ ;
/*!50106 DROP EVENT IF EXISTS `auto_available_cancel_reservations` */;
DELIMITER ;;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;;
/*!50003 SET character_set_client  = utf8mb4 */ ;;
/*!50003 SET character_set_results = utf8mb4 */ ;;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;;
/*!50003 SET @saved_time_zone      = @@time_zone */ ;;
/*!50003 SET time_zone             = 'SYSTEM' */ ;;
/*!50106 CREATE*/ /*!50117 DEFINER=`root`@`localhost`*/ /*!50106 EVENT `auto_available_cancel_reservations` ON SCHEDULE EVERY 1 MINUTE STARTS '2025-11-21 13:05:16' ON COMPLETION NOT PRESERVE ENABLE DO UPDATE trip_seats ts
    INNER JOIN seats s ON ts.seat_id = s.seat_id
     INNER JOIN trips t ON ts.trip_id = t.trip_id
      INNER JOIN reservations r ON r.trip_id = t.trip_id
    INNER JOIN reservation_passengers rp2 ON rp2.reservation_id = r.reservation_id
    AND rp2.seat_name = s.seat_no
	
    SET ts.status = 'AVAILABLE'
   
    WHERE rp2.reservation_id IN (
        SELECT reservation_id
        FROM reservations
        WHERE status = 'CANCELLED'
    ) */ ;;
/*!50003 SET time_zone             = @saved_time_zone */ ;;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;;
/*!50003 SET character_set_client  = @saved_cs_client */ ;;
/*!50003 SET character_set_results = @saved_cs_results */ ;;
/*!50003 SET collation_connection  = @saved_col_connection */ ;;
/*!50106 DROP EVENT IF EXISTS `auto_cancel_unpaid_reservations` */;;
DELIMITER ;;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;;
/*!50003 SET character_set_client  = utf8mb4 */ ;;
/*!50003 SET character_set_results = utf8mb4 */ ;;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;;
/*!50003 SET @saved_time_zone      = @@time_zone */ ;;
/*!50003 SET time_zone             = 'SYSTEM' */ ;;
/*!50106 CREATE*/ /*!50117 DEFINER=`root`@`localhost`*/ /*!50106 EVENT `auto_cancel_unpaid_reservations` ON SCHEDULE EVERY 1 MINUTE STARTS '2025-11-21 13:05:16' ON COMPLETION NOT PRESERVE ENABLE DO UPDATE reservations
    SET status = 'CANCELLED'
    WHERE status = 'PENDING'
      AND TIMESTAMPDIFF(MINUTE, created_at, NOW()) >= 25 */ ;;
/*!50003 SET time_zone             = @saved_time_zone */ ;;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;;
/*!50003 SET character_set_client  = @saved_cs_client */ ;;
/*!50003 SET character_set_results = @saved_cs_results */ ;;
/*!50003 SET collation_connection  = @saved_col_connection */ ;;
/*!50106 DROP EVENT IF EXISTS `UpdateBusAndDriverStatus` */;;
DELIMITER ;;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;;
/*!50003 SET character_set_client  = utf8mb4 */ ;;
/*!50003 SET character_set_results = utf8mb4 */ ;;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;;
/*!50003 SET @saved_time_zone      = @@time_zone */ ;;
/*!50003 SET time_zone             = 'SYSTEM' */ ;;
/*!50106 CREATE*/ /*!50117 DEFINER=`root`@`localhost`*/ /*!50106 EVENT `UpdateBusAndDriverStatus` ON SCHEDULE EVERY 1 MINUTE STARTS '2025-09-11 08:00:11' ON COMPLETION NOT PRESERVE ENABLE DO BEGIN
    
    UPDATE trips t
    JOIN (SELECT trip_id, MAX(actual_arrival) AS last_arrival
          FROM trip_parts
          GROUP BY trip_id) tp ON t.trip_id = tp.trip_id
    JOIN buses b ON t.bus_id = b.bus_id
    JOIN drivers d ON t.driver_id = d.driver_id
    SET b.bus_status = 'ON TRIP',
        d.status = 'ON TRIP'
    WHERE NOW() BETWEEN t.trip_start_time AND tp.last_arrival;

   
    UPDATE trips t
    JOIN (
        SELECT trip_id, MAX(actual_arrival) AS last_arrival
        FROM trip_parts
        GROUP BY trip_id
    ) tp ON t.trip_id = tp.trip_id
    JOIN buses b ON t.bus_id = b.bus_id
    JOIN drivers d ON t.driver_id = d.driver_id
    SET b.bus_status = 'AVAILABLE',
        d.status = 'AVAILABLE'
    WHERE tp.last_arrival < NOW();
END */ ;;
/*!50003 SET time_zone             = @saved_time_zone */ ;;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;;
/*!50003 SET character_set_client  = @saved_cs_client */ ;;
/*!50003 SET character_set_results = @saved_cs_results */ ;;
/*!50003 SET collation_connection  = @saved_col_connection */ ;;
DELIMITER ;
/*!50106 SET TIME_ZONE= @save_time_zone */ ;

--
-- Dumping routines for database 'busticketing'
--
/*!50003 DROP PROCEDURE IF EXISTS `CreateTrip` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `CreateTrip`(
    IN p_route_id BIGINT,
    IN p_bus_id BIGINT,
    IN p_trip_date DATE,
    IN p_start_time TIME,
    IN p_arrival_time TIME,
    IN p_fare_amount DECIMAL(10,2)
)
BEGIN
    DECLARE v_bus_status VARCHAR(20);
    DECLARE v_bus_conflict_schedules INT DEFAULT 0;
    DECLARE v_trip_id BIGINT;
    DECLARE v_travel_time INT DEFAULT 0;
    DECLARE v_route_active BOOLEAN;
    DECLARE v_new_end TIME;

    -- Validate route
    SELECT travel_time, is_active
      INTO v_travel_time, v_route_active
      FROM routes
     WHERE route_id = p_route_id;

    IF v_travel_time IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Route not found.';
    END IF;

    IF v_route_active = 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Route is inactive.';
    END IF;

    IF v_travel_time <= 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Invalid travel time.';
    END IF;

    -- Validate date (trip must be today or future)
    IF p_trip_date < CURDATE() THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Date already passed.';
    END IF;

    -- Compute new arrival time
    SET v_new_end = ADDTIME(p_start_time, SEC_TO_TIME(v_travel_time * 60));

    -- Validate bus
    SELECT bus_status
      INTO v_bus_status
      FROM buses
     WHERE bus_id = p_bus_id;

    IF v_bus_status IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Bus not found.';
    END IF;

    IF v_bus_status = 'MAINTENANCE' THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Bus is under maintenance.';
    END IF;

    -- Check schedule conflicts
    SELECT COUNT(*)
      INTO v_bus_conflict_schedules
      FROM trips t
     WHERE t.bus_id = p_bus_id
       AND t.trip_date = p_trip_date
       AND (
            (p_start_time BETWEEN t.departure_time AND t.arrival_time)
            OR (v_new_end BETWEEN t.departure_time AND t.arrival_time)
            OR (p_start_time < t.departure_time AND v_new_end > t.arrival_time)
       );

    IF v_bus_conflict_schedules > 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Bus has another trip at this time.';
    END IF;

    -- Insert trip
    INSERT INTO trips (route_id, bus_id, trip_date, departure_time, arrival_time, fare)
    VALUES (p_route_id, p_bus_id, p_trip_date, p_start_time, p_arrival_time, p_fare_amount);

    SET v_trip_id = LAST_INSERT_ID();

    -- Generate seats
    CALL GenerateTripSeats(v_trip_id);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `GeneratetripPartsByDateAndOriginDestination` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `GeneratetripPartsByDateAndOriginDestination`(
    IN p_date DATE,
    IN p_origin VARCHAR(255),
    IN p_destination VARCHAR(255)
)
BEGIN

	IF  p_origin <> '' AND  p_destination <> '' THEN
    SELECT  
        tp.trip_part_id AS TripPartId, 
        tp.trip_id AS TripId, 
        bt.name AS BusType, 
        t1.name AS 'From',
        t2.name AS 'To',
        t.trip_date AS DepartureDate,
        t.trip_start_time As ScheduleTime,
        tp.sched_departure AS DepartureTime,
        tp.sched_arrival AS ArrivalTime,
        tps.travel_time AS TravelTime,
        b.plate_no AS PlateNo,
        t.trip_status As Status,
        COALESCE((
            SELECT SUM(f2.amount)
            FROM fares f2
            WHERE f2.route_id = r.route_id
              AND f2.class_id = bt.class_id
              AND f2.from_sequence >= rs1.stop_sequence
              AND f2.to_sequence <= rs2.stop_sequence
        ), 0) AS Fare
    FROM trip_parts tp
    INNER JOIN trips t ON tp.trip_id = t.trip_id
    INNER JOIN routes r ON t.route_id = r.route_id
    INNER JOIN buses b ON t.bus_id = b.bus_id
    INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
    INNER JOIN terminals t1 ON t1.terminal_id = tp.from_terminal_id
    INNER JOIN terminals t2 ON t2.terminal_id = tp.to_terminal_id
    INNER JOIN route_stops rs1 ON rs1.route_id = r.route_id AND rs1.terminal_id = tp.from_terminal_id
    INNER JOIN route_stops rs2 ON rs2.route_id = r.route_id AND rs2.terminal_id = tp.to_terminal_id
    LEFT JOIN terminal_pairs tps ON tps.from_terminal_id = rs1.terminal_id AND tps.to_terminal_id = rs2.terminal_id
    LEFT JOIN classes c ON bt.class_id = c.class_id 
    WHERE DATE(t.trip_date) = p_date
      AND LOWER(TRIM(t1.name)) = LOWER(TRIM(p_origin))
      AND LOWER(TRIM(t2.name)) = LOWER(TRIM(p_destination));
      ELSE 
      
        SELECT  
        tp.trip_part_id AS TripPartId, 
        tp.trip_id AS TripId, 
        bt.name AS BusType, 
        t1.name AS 'From',
        t2.name AS 'To',
        t.trip_date AS DepartureDate,
        t.trip_start_time As ScheduleTime,
        tp.sched_departure AS DepartureTime,
        tp.sched_arrival AS ArrivalTime,
        tps.travel_time AS TravelTime,
        b.plate_no AS PlateNo,
        t.trip_status As Status,
        COALESCE((
            SELECT SUM(f2.amount)
            FROM fares f2
            WHERE f2.route_id = r.route_id
              AND f2.class_id = bt.class_id
              AND f2.from_sequence >= rs1.stop_sequence
              AND f2.to_sequence <= rs2.stop_sequence
        ), 0) AS Fare
    FROM trip_parts tp
    INNER JOIN trips t ON tp.trip_id = t.trip_id
    INNER JOIN routes r ON t.route_id = r.route_id
    INNER JOIN buses b ON t.bus_id = b.bus_id
    INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
    INNER JOIN terminals t1 ON t1.terminal_id = tp.from_terminal_id
    INNER JOIN terminals t2 ON t2.terminal_id = tp.to_terminal_id
    INNER JOIN route_stops rs1 ON rs1.route_id = r.route_id AND rs1.terminal_id = tp.from_terminal_id
    INNER JOIN route_stops rs2 ON rs2.route_id = r.route_id AND rs2.terminal_id = tp.to_terminal_id
    LEFT JOIN terminal_pairs tps ON tps.from_terminal_id = rs1.terminal_id AND tps.to_terminal_id = rs2.terminal_id
    LEFT JOIN classes c ON bt.class_id = c.class_id 
    WHERE DATE(t.trip_date) = p_date;
      END IF;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `GenerateTripsByDateAndOriginDestination` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `GenerateTripsByDateAndOriginDestination`(
    IN p_date DATE,
    IN p_origin VARCHAR(255),
    IN p_destination VARCHAR(255)
)
BEGIN
    IF p_origin <> '' AND p_destination <> '' THEN
        SELECT 
            t.trip_id AS TripId,
            bt.name AS BusType,
            r.origin AS Origin,
            r.destination AS Destination,
            t.trip_date AS TripDate,
            t.departure_time AS DepartureTime,
            t.arrival_time AS ArrivalTime,
            t.fare AS Fare,
            b.plate_no AS PlateNo,
            t.trip_status AS Status,
            bc.company_name AS Company
        FROM trips t
        INNER JOIN routes r ON t.route_id = r.route_id
        INNER JOIN buses b ON t.bus_id = b.bus_id
        INNER JOIN bus_company bc ON b.company_id = bc.company_id
        INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
        WHERE DATE(t.trip_date) = p_date
          AND LOWER(TRIM(r.origin)) = LOWER(TRIM(p_origin))
          AND LOWER(TRIM(r.destination)) = LOWER(TRIM(p_destination));
    ELSE
        SELECT 
            t.trip_id AS TripId,
            bt.name AS BusType,
            r.origin AS Origin,
            r.destination AS Destination,
            t.trip_date AS TripDate,
            t.departure_time AS DepartureTime,
            t.arrival_time AS ArrivalTime,
            t.fare AS Fare,
            b.plate_no AS PlateNo,
            t.trip_status AS Status,
            bc.company_name AS Company
        FROM trips t
        INNER JOIN routes r ON t.route_id = r.route_id
        INNER JOIN buses b ON t.bus_id = b.bus_id
        INNER JOIN bus_company bc ON b.company_id = bc.company_id
        INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
        WHERE DATE(t.trip_date) = p_date;
    END IF;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `GenerateTripSeats` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `GenerateTripSeats`(IN p_trip_id INT)
BEGIN
    DECLARE v_bus_id INT;
    DECLARE v_bus_type_id INT;
    DECLARE v_count INT;

    -- check if trip exists and get its bus
    SELECT bus_id INTO v_bus_id
    FROM trips
    WHERE trip_id = p_trip_id;

    IF v_bus_id IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Trip not found';
    END IF;

    -- get the bus type for the trip
    SELECT bus_type_id INTO v_bus_type_id
    FROM buses
    WHERE bus_id = v_bus_id;

    IF v_bus_type_id IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bus type not found for this trip';
    END IF;

    -- check if seats already exist for this trip
    SELECT COUNT(*) INTO v_count
    FROM trip_seats
    WHERE trip_id = p_trip_id;

    IF v_count > 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Trip seats already generated for this trip';
    END IF;

    -- insert available seats based on bus type
    INSERT INTO trip_seats (trip_id, seat_id, status)
    SELECT p_trip_id, s.seat_id, 'AVAILABLE'
    FROM seats s
    WHERE s.bus_type_id = v_bus_type_id;

END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `GetAllCompanyRevenueByMonthYear` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `GetAllCompanyRevenueByMonthYear`(
    IN p_year INT,
    IN p_month INT
)
BEGIN
    DECLARE start_date DATE;
    DECLARE end_date DATE;
    
    -- Build date range for the month
    SET start_date = DATE(CONCAT(p_year, '-', LPAD(p_month, 2, '0'), '-01'));
    SET end_date   = LAST_DAY(start_date);
    
    SELECT 
        bc.company_name,
        p_year AS year,
        p_month AS month,
        IFNULL(SUM(p.amount), 0) AS total_revenue,
        IFNULL(SUM(p.amount), 0) * 0.05 AS commission
    FROM bus_company bc
    LEFT JOIN buses b ON bc.company_id = b.company_id
    LEFT JOIN trips t ON b.bus_id = t.bus_id 
        AND t.trip_date BETWEEN start_date AND end_date
    LEFT JOIN reservations r ON t.trip_id = r.trip_id
    LEFT JOIN payments p ON p.reservation_id = r.reservation_id
        AND p.payment_date BETWEEN start_date AND end_date
    GROUP BY bc.company_id, bc.company_name
    ORDER BY bc.company_name;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `GetRevenueAndCommissionByCompanyAndMonth` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `GetRevenueAndCommissionByCompanyAndMonth`(
    IN p_company_name VARCHAR(255),
    IN p_year INT,
    IN p_month INT
)
BEGIN
    SELECT 
        b.company_name,
        YEAR(p.payment_date) AS year,
        MONTH(p.payment_date) AS month,
        SUM(p.amount) AS total_revenue,
        SUM(p.amount) * 0.05 AS commission
    FROM payments p 
    INNER JOIN reservations r ON p.reservation_id = r.reservation_id
    INNER JOIN trips t ON r.trip_id = t.trip_id
    INNER JOIN buses b ON t.bus_id = b.bus_id
    WHERE b.company_name = p_company_name
      AND YEAR(p.payment_date) = p_year
      AND MONTH(p.payment_date) = p_month
    GROUP BY b.company_name, YEAR(p.payment_date), MONTH(p.payment_date);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `ReservationDetails` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `ReservationDetails`(
	OUT p_reservation_id BIGINT,
    IN p_trip_id BIGINT,
	IN p_contact_name VARCHAR(200),
    IN p_contact_email VARCHAR(150),
    IN p_contact_phone VARCHAR(50)
)
BEGIN
    
	INSERT INTO Reservations(trip_id, contact_name, contact_email, contact_phone) 
    VALUES(p_trip_id, p_contact_name, p_contact_email, p_contact_phone);
    
    SET p_reservation_id = LAST_INSERT_ID();
    
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `ReservationPassengerDetails` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `ReservationPassengerDetails`(
	IN p_reservation_id BIGINT,
    IN p_trip_seat_id VARCHAR(200),
    IN p_full_name  VARCHAR(100)
)
BEGIN
	INSERT INTO reservation_passengers(reservation_id, seat_name, full_name) 
    VALUES (p_reservation_id, p_trip_seat_id, p_full_name);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `ReservationPassengerDetails2` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `ReservationPassengerDetails2`(
	IN p_reservation_id BIGINT,
    IN p_trip_seat_id VARCHAR(200),
    IN p_full_name  VARCHAR(100),
    IN p_passenger_type VARCHAR(255)
)
BEGIN
	INSERT INTO reservation_passengers(reservation_id, seat_name, full_name,type) 
    VALUES (p_reservation_id, p_trip_seat_id, p_full_name,p_passenger_type);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-11-25 20:27:28
