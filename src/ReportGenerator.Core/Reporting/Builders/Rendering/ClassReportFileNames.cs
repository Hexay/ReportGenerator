using System;
using System.Collections.Generic;

namespace Palmmedia.ReportGenerator.Core.Reporting.Builders.Rendering
{
    /// <summary>
    /// The unique file names of the class reports.
    /// </summary>
    internal class ClassReportFileNames
    {
        private readonly Dictionary<string, string> fileNameByClass = new Dictionary<string, string>();

        private readonly HashSet<string> usedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the file name of the given class.
        /// </summary>
        /// <param name="key">The key of the class.</param>
        /// <param name="fileName">The file name.</param>
        /// <returns><c>true</c> if the class already has a file name.</returns>
        public bool TryGetValue(string key, out string fileName) => this.fileNameByClass.TryGetValue(key, out fileName);

        /// <summary>
        /// Determines whether the file name belongs to another class, ignoring the case.
        /// </summary>
        /// <param name="fileName">The file name.</param>
        /// <returns><c>true</c> if the file name is already used.</returns>
        public bool IsUsed(string fileName) => this.usedFileNames.Contains(fileName);

        /// <summary>
        /// Adds the file name of a class.
        /// </summary>
        /// <param name="key">The key of the class.</param>
        /// <param name="fileName">The file name.</param>
        public void Add(string key, string fileName)
        {
            this.fileNameByClass.Add(key, fileName);
            this.usedFileNames.Add(fileName);
        }
    }
}