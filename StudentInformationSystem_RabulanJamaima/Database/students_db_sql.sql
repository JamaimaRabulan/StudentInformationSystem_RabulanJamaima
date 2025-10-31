-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Oct 31, 2025 at 01:21 PM
-- Server version: 8.0.43
-- PHP Version: 8.3.16

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `students_db`
--
CREATE DATABASE IF NOT EXISTS `students_db` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `students_db`;

-- --------------------------------------------------------

--
-- Table structure for table `students_info`
--

DROP TABLE IF EXISTS `students_info`;
CREATE TABLE IF NOT EXISTS `students_info` (
  `student_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) NOT NULL,
  `age` int NOT NULL,
  `course` varchar(50) NOT NULL,
  `email` varchar(100) NOT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`student_id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `students_info`
--

INSERT INTO `students_info` (`student_id`, `full_name`, `age`, `course`, `email`, `created_at`) VALUES
(2, 'Kim Ricaro', 21, 'BSIT', 'KimRicaro@gmail.com', '2025-10-30 09:08:26'),
(3, 'Mark Santos', 22, 'BSEd', 'mark.santos@gmail.com', '2025-10-30 09:08:26'),
(4, 'Ella Cruz', 19, 'BSBA', 'ella.cruz@gmail.com', '2025-10-30 09:08:26'),
(5, 'Jamaima Rabulan', 20, 'BSIT', 'jhairabulan@gmail.com', '2025-10-30 09:08:53'),
(6, 'Kim Ricaro', 21, 'BSIT', 'KimRicaro@gmail.com', '2025-10-30 09:08:53'),
(7, 'Mark Santos', 22, 'BSEd', 'mark.santos@gmail.com', '2025-10-30 09:08:53'),
(8, 'Ella Cruz', 19, 'BSBA', 'ella.cruz@gmail.com', '2025-10-30 09:08:53'),
(9, 'Jamaima Rabulan', 20, 'BSIT', 'jhairabulan@gmail.com', '2025-10-30 09:19:45'),
(10, 'Kim Ricaro', 21, 'BSIT', 'KimRicaro@gmail.com', '2025-10-30 09:19:45'),
(11, 'Mark Santos', 22, 'BSEd', 'mark.santos@gmail.com', '2025-10-30 09:19:45'),
(12, 'Ella Cruz', 19, 'BSBA', 'ella.cruz@gmail.com', '2025-10-30 09:19:45');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
